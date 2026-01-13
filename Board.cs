
using System.Text;

namespace SolitaireSolver;

public enum CardColor
{
    None,
    Black,
    Green,
    Red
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

public enum OperationType
{
    ColumnToColumn,
    ColumnToSingle,
    ColumnToStack,
    SingleToColumn,
    SingleToStack,
    Gather
}

public record Operation(
    OperationType Type,
    int FromIndex,
    int ToIndex,
    int Count
);

public record Card(CardPoint Point, CardColor Color);

public class Board
{
    public Card[] Singles = new Card[3];
    public bool[] Gathered = new bool[3];
    public List<Card>[] Columns = new List<Card>[8];
    public Card[] Stacks = new Card[3];
    public HashSet<int> exploredStates = [];
    public int[] Order = [0, 0, 0];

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
        for (int i = 0; i < Gathered.Length; i++)
        {
            Gathered[i] = false;
        }
    }

    public void AddCardToColumn(int columnIndex, Card card)
    {
        Columns[columnIndex].Add(card);
    }

    private static string CardToString(Card card)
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
        foreach (var (idx, card) in Singles.Index())
        {
            sb.Append(' ').Append(Gathered[idx] ? "[**]" : CardToString(card));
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

    private bool CanUpdate(Card card)
    {
        CardPoint minPoint = Stacks.Min(c => c.Point);
        CardColor color = card.Color;
        if (card.Color == CardColor.None)
        {
            return card.Point == CardPoint.Flower;
        }
        CardPoint point = card.Point;
        switch (point)
        {
            case CardPoint.Cp1:
                return true;
            case CardPoint.Cp2:
                if (Stacks[(int)color - 1].Point == CardPoint.Cp1)
                {
                    return true;
                }
                break;
            case CardPoint.WhiteDragon:
            case CardPoint.GreenDragon:
            case CardPoint.RedDragon:
                break;
            default:
                if ((int)point - 1 == (int)minPoint && Stacks[(int)color - 1].Point == minPoint)
                {
                    return true;
                }
                break;
        }
        return false;
    }

    public int Update()
    {
        int count = 0;
        bool needUpdate = true;
        while (needUpdate)
        {
            count += 1;
            needUpdate = false;
            CardPoint minPoint = Stacks.Min(card => card.Point);
            foreach (var column in Columns)
            {
                if (column.Count > 0)
                {
                    var lastCard = column.Last();
                    if (CanUpdate(lastCard))
                    {
                        if (lastCard.Point != CardPoint.Flower)
                        {
                            Stacks[(int)lastCard.Color - 1] = lastCard;
                        }
                        if (lastCard.Point == CardPoint.Cp1)
                        {
                            Order[(int)lastCard.Color - 1] = Order.Max() + 1;
                        }
                        column.RemoveAt(column.Count - 1);
                        needUpdate = true;
                    }
                }
            }
        }
        return count;
    }

    public bool IsValid(Operation op)
    {
        switch (op.Type)
        {
            case OperationType.ColumnToSingle:
                return Singles[op.ToIndex].Point == CardPoint.None && !Gathered[op.ToIndex];
            case OperationType.ColumnToStack:
                {
                    Card card = Columns[op.FromIndex].Last();
                    return card.Color != CardColor.None && Stacks[(int)card.Color-1].Point + 1 == card.Point;
                }
            case OperationType.SingleToColumn:
                {
                    Card singleCard = Singles[op.FromIndex];
                    if (Columns[op.ToIndex].Count == 0)
                    {
                        return true;
                    }
                    Card destCard = Columns[op.ToIndex].Last();
                    return singleCard.Color != destCard.Color && (int)singleCard.Point + 1 == (int)destCard.Point;
                }
            case OperationType.SingleToStack:
                {
                    Card card = Singles[op.FromIndex];
                    return card.Color != CardColor.None && Stacks[(int)card.Color - 1].Point + 1 == card.Point;
                }
            case OperationType.ColumnToColumn:
                {
                    if (Columns[op.FromIndex].Count < op.Count)
                    {
                        return false;
                    }
                    for (int i = 1; i < op.Count; ++i)
                    {
                        if (Columns[op.FromIndex][^ (i + 1)].Color == Columns[op.FromIndex][^ i].Color ||
                            (int)Columns[op.FromIndex][^ (i + 1)].Point != (int)Columns[op.FromIndex][^ i].Point + 1 ||
                            Columns[op.FromIndex][^i].Color == CardColor.None)
                        {
                            return false;
                        }
                    }
                    Card movingCard = Columns[op.FromIndex][^op.Count];
                    if (movingCard.Color == CardColor.None)
                    {
                        return false;
                    }
                    if (Columns[op.ToIndex].Count == 0)
                    {
                        return true;
                    }
                    Card destCard = Columns[op.ToIndex].Last();
                    if (destCard.Color == CardColor.None)
                    {
                        return false;
                    }
                    return movingCard.Color != destCard.Color && (int)movingCard.Point + 1 == (int)destCard.Point;
                }
            case OperationType.Gather:
                {
                    CardPoint dragonPoint = CardPoint.RedDragon + op.FromIndex;
                    int singleCount = Singles.Count(c => c.Point == dragonPoint);
                    int columnCount = Columns.Count(col => col.Count > 0 && col.Last().Point == dragonPoint);
                    return singleCount >= 1 && singleCount + columnCount == 4;
                }
        }
        return false;
    }

    public List<Operation> GetValidOperations()
    {
        if (exploredStates.Contains(GetHashCode()))
        {
            return [];
        }
        List<Operation> operations = [];
        // Column to Column
        for (int fromCol = 0; fromCol < Columns.Length; fromCol++)
        {
            for (int toCol = 0; toCol < Columns.Length; toCol++)
            {
                if (fromCol != toCol)
                {
                    for (int count = 1; count <= Columns[fromCol].Count; count++)
                    {
                        operations.Add(new Operation(OperationType.ColumnToColumn, fromCol, toCol, count));
                    }
                }
            }
        }
        // Column to Single
        for (int fromCol = 0; fromCol < Columns.Length; fromCol++)
        {
            for (int toSingle = 0; toSingle < Singles.Length; toSingle++)
            {
                if (Columns[fromCol].Count > 0)
                {
                    operations.Add(new Operation(OperationType.ColumnToSingle, fromCol, toSingle, 1));
                }
            }
        }
        // Column to Stack
        for (int fromCol = 0; fromCol < Columns.Length; fromCol++)
        {
            if (Columns[fromCol].Count > 0)
            {
                operations.Add(new Operation(OperationType.ColumnToStack, fromCol, -1, 1));
            }
        }
        // Single to Column && Single to Stack
        for (int fromSingle = 0; fromSingle < Singles.Length; fromSingle++)
        {
            if (Singles[fromSingle].Point != CardPoint.None)
            {
                operations.Add(new Operation(OperationType.SingleToStack, fromSingle, -1, 1));
                for (int toCol = 0; toCol < Columns.Length; toCol++)
                {
                    operations.Add(new Operation(OperationType.SingleToColumn, fromSingle, toCol, 1));
                }
            }
        }
        // Gather
        for (int dragonIndex = 0; dragonIndex < 3; dragonIndex++)
        {
            operations.Add(new Operation(OperationType.Gather, dragonIndex, -1, 0));
        }
        return [.. operations.Where(IsValid)];
    }

    public int RunOperation(Operation op)
    {
        exploredStates.Add(GetHashCode());
        switch (op.Type)
        {
            case OperationType.ColumnToColumn:
                {
                    var movingCards = Columns[op.FromIndex].GetRange(Columns[op.FromIndex].Count - op.Count, op.Count);
                    Columns[op.FromIndex].RemoveRange(Columns[op.FromIndex].Count - op.Count, op.Count);
                    Columns[op.ToIndex].AddRange(movingCards);
                    break;
                }
            case OperationType.ColumnToSingle:
                {
                    var card = Columns[op.FromIndex].Last();
                    Columns[op.FromIndex].RemoveAt(Columns[op.FromIndex].Count - 1);
                    Singles[op.ToIndex] = card;
                    break;
                }
            case OperationType.ColumnToStack:
                {
                    var card = Columns[op.FromIndex].Last();
                    Columns[op.FromIndex].RemoveAt(Columns[op.FromIndex].Count - 1);
                    Stacks[(int)card.Color - 1] = card;
                    break;
                }
            case OperationType.SingleToColumn:
                {
                    var card = Singles[op.FromIndex];
                    Singles[op.FromIndex] = new Card(CardPoint.None, CardColor.None);
                    Columns[op.ToIndex].Add(card);
                    break;
                }
            case OperationType.SingleToStack:
                {
                    var card = Singles[op.FromIndex];
                    Singles[op.FromIndex] = new Card(CardPoint.None, CardColor.None);
                    Stacks[(int)card.Color - 1] = card;
                    break;
                }
            case OperationType.Gather:
                {
                    CardPoint dragonPoint = CardPoint.RedDragon + op.FromIndex;
                    for (int i = 0; i < Singles.Length; i++)
                    {
                        if (Singles[i].Point == dragonPoint)
                        {
                            Singles[i] = new Card(CardPoint.None, CardColor.None);
                        }
                    }
                    for (int col = 0; col < Columns.Length; col++)
                    {
                        if (Columns[col].Count > 0 && Columns[col].Last().Point == dragonPoint)
                        {
                            Columns[col].RemoveAt(Columns[col].Count - 1);
                        }
                    }
                    for (int i = 0; i < Singles.Length; i++)
                    {
                        if (Singles[i].Point == CardPoint.None && !Gathered[i])
                        {
                            Gathered[i] = true;
                            break;
                        }
                    }
                    break;
                }
        }
        return Update();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Board other) return false;
        return GetHashCode() == other.GetHashCode();
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        foreach (var c in Singles) hash.Add(c);
        foreach (var s in Stacks) hash.Add(s);
        foreach (var g in Gathered) hash.Add(g);
        foreach (var col in Columns)
        {
            foreach (var c in col) hash.Add(c);
            hash.Add(col.Count);
        }
        return hash.ToHashCode();
    }

    public Board Clone()
    {
        Board newBoard = new();
        for (int i = 0; i < Singles.Length; i++)
        {
            newBoard.Singles[i] = Singles[i];
        }
        for (int i = 0; i < Stacks.Length; i++)
        {
            newBoard.Stacks[i] = Stacks[i];
        }
        for (int i = 0; i < Columns.Length; i++)
        {
            newBoard.Columns[i] = [.. Columns[i]];
        }
        for (int i = 0; i < Gathered.Length; i++)
        {
            newBoard.Gathered[i] = Gathered[i];
        }
        newBoard.exploredStates = [.. exploredStates];
        return newBoard;
    }
}
