using OpenCvSharp;

namespace SolitaireSolver;

public class ImageProcessor
{
    private Point2d _clipsColumnsTopLeft = new(823, 793);
    private Point2d _columnsTopLeft = new(820, 785);
    private Point2d _clipsCardSize = new(37, 42);
    private Point2d _cardSize = new(45, 60);
    private Point2d _clipsCardOffset = new(304, 62);
    private Point2d _cardOffset = new(304, 62);

    private Dictionary<Mat, Card> _cardTemplates = [];

    public ImageProcessor()
    {
        string[] colorStrs = ["black", "green", "red"];
        for(int i = (int)CardPoint.Cp1; i <= (int)CardPoint.Cp9; ++i)
        {
            for (int c = (int)CardColor.Black; c <= (int)CardColor.Red; ++c)
            {
                string path = $"assets/{colorStrs[c - 1]}{i}.png";
                Mat template = Cv2.ImRead(path);
                _cardTemplates[template] = new Card((CardPoint)i, (CardColor)c);
            }
        }
        _cardTemplates[Cv2.ImRead($"assets/flower.png")] = new Card(CardPoint.Flower, CardColor.None);
        _cardTemplates[Cv2.ImRead($"assets/red_dragon.png")] = new Card(CardPoint.RedDragon, CardColor.None);
        _cardTemplates[Cv2.ImRead($"assets/green_dragon.png")] = new Card(CardPoint.GreenDragon, CardColor.None);
        _cardTemplates[Cv2.ImRead($"assets/white_dragon.png")] = new Card(CardPoint.WhiteDragon, CardColor.None);
    }

    public void SaveClips(Mat screenshot)
    {
        for (int col = 0; col < 8; ++col)
        {
            for (int row = 0; row < 5; ++row)
            {
                Point2d topLeft = new(
                    _clipsColumnsTopLeft.X + col * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y + row * _clipsCardOffset.Y);
                Rect roi = new(
                    (int)topLeft.X,
                    (int)topLeft.Y,
                    (int)_clipsCardSize.X,
                    (int)_clipsCardSize.Y);
                // screenshot[roi].SaveImage($"assets/clip_col{col}_row{row}.png");
            }
        }
    }

    public Board ImageToBoard(Mat screenshot)
    {
        Board board = new();
        for (int row = 0; row < 5; ++row)
        {
            for (int col = 0; col < 8; ++col)
            {
                Point2d topLeft = new(
                    _columnsTopLeft.X + col * _cardOffset.X,
                    _columnsTopLeft.Y + row * _cardOffset.Y);
                Rect roi = new(
                    (int)topLeft.X,
                    (int)topLeft.Y,
                    (int)_cardSize.X,
                    (int)_cardSize.Y);
                double bestMatch = 0.0;
                Card? bestCard = null;
                foreach (var (template, card) in _cardTemplates)
                {
                    Mat clip = screenshot[roi];
                    Mat result = new();
                    Cv2.MatchTemplate(clip, template, result, TemplateMatchModes.CCoeffNormed);
                    Cv2.MinMaxLoc(result, out double minVal, out double maxVal);
                    if (maxVal > bestMatch)
                    {
                        bestMatch = maxVal;
                        bestCard = card;
                    }
                }
                if (bestMatch >= 0.8 && bestCard != null)
                {
                    board.AddCardToColumn(col, bestCard);
                }
            }
        }
        for (int c = (int)CardColor.Black; c <= (int)CardColor.Red; ++c)
        {
            for(int i = (int)CardPoint.Cp9; i >= (int)CardPoint.Cp1; --i)
            {
                if (board.Columns.All(col => col.All(card => card != new Card((CardPoint)i, (CardColor)c))))
                {
                    board.Stacks[c-1] = new Card((CardPoint)i, (CardColor)c);
                    board.Order[c-1] = board.Order.Max() + 1;
                    break;
                }
            }
        }
        return board;
    }

    // public Mat BoardToImage(Board board)
    // {
    // }
}