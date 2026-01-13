
using System.Text;

namespace SolitaireSolver;

public enum CardColor
{
    None,
    Red,
    Green,
    Black
}

public enum CardPoint
{
    None,
    Cp1, Cp2, Cp3, Cp4, Cp5, Cp6, Cp7, Cp8, Cp9,
    Flower,
    RedDragon,
    GreenDragon,
    WhiteDragon
}

public record Card(CardPoint Point, CardColor Color);

public class Board
{
    public Card[] Singles = new Card[3];
    public List<Card>[] Columns = new List<Card>[8];
    public Card[] Stacks = new Card[3];

    public Board()
    {
        for (int i = 0; i < Columns.Length; i++)
        {
            Columns[i] = [];
        }
        for (int i = 0; i < Singles.Length; i++)
        {
            Singles[i] = new Card(CardPoint.None, CardColor.None);
        }
        for (int i = 0; i < Stacks.Length; i++)
        {
            Stacks[i] = new Card(CardPoint.None, CardColor.None);
        }
    }

    public void AddCardToColumn(int columnIndex, Card card)
    {
        Columns[columnIndex].Add(card);
    }

    private string CardToString(Card card)
    {
        StringBuilder sb = new("[");
        sb.Append(card.Color switch
        {
            CardColor.Red => "R",
            CardColor.Green => "G",
            CardColor.Black => "B",
            _ => "",
        });
        sb.Append(card.Point switch
        {
            CardPoint.None => "  ",
            CardPoint.Cp1 => "1",
            CardPoint.Cp2 => "2",
            CardPoint.Cp3 => "3",
            CardPoint.Cp4 => "4",
            CardPoint.Cp5 => "5",
            CardPoint.Cp6 => "6",
            CardPoint.Cp7 => "7",
            CardPoint.Cp8 => "8",
            CardPoint.Cp9 => "9",
            CardPoint.Flower => "FL",
            CardPoint.RedDragon => "RD",
            CardPoint.GreenDragon => "GD",
            CardPoint.WhiteDragon => "WD",
            _ => "",
        });
        return sb.Append(']').ToString();
    }

    public override string ToString()
    {
        StringBuilder sb = new();
        sb.Append("Singles:");
        foreach (var card in Singles)
        {
            sb.Append(' ').Append(CardToString(card));
        }
        sb.AppendLine();
        sb.Append("Stacks:");
        foreach (var card in Stacks)
        {
            sb.Append(' ').Append(CardToString(card));
        }
        sb.AppendLine();
        sb.AppendLine("Columns:");
        int maxHeight = Columns.Max(col => col.Count);
        for (int row = 0; row < maxHeight; row++)
        {
            for (int col = 0; col < Columns.Length; col++)
            {
                if (row < Columns[col].Count)
                {
                    sb.Append(CardToString(Columns[col][row]));
                }
                else
                {
                    sb.Append("    ");
                }
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}