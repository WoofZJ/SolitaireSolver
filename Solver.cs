namespace SolitaireSolver;

public static class Solver
{
    public static bool RandomSolve(Board board, Stack<Operation> solution)
    {
        if (board.Columns.All(col => col.Count == 0) && board.Stacks.All(s => s.Point == CardPoint.Cp9))
        {
            return true;
        }
        var validOps = board.GetValidOperations();
        var gatherOps = validOps.Where(op => op.Type == OperationType.Gather).ToList();
        validOps.RemoveAll(op => op.Type == OperationType.Gather);
        validOps = validOps.Shuffle().ToList();
        validOps.InsertRange(0, gatherOps);
        foreach (var op in validOps.Take(10))
        {
            Board newBoard = board.Clone();
            solution.Push(op);
            newBoard.RunOperation(op);
            if (RandomSolve(newBoard, solution))
            {
                return true;
            }
            else if (solution.Count > 0)
            {
                solution.Pop();
            }
        }
        return false;
    }
}