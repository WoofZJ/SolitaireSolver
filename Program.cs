using SolitaireSolver;
using OpenCvSharp;

await Task.Delay(1000); // Wait a moment to switch to the game window
Mat screenshot = Executor.CaptureScreen();
screenshot.SaveImage("screenshot.png");
ImageProcessor processor = new();
Board board = processor.ImageToBoard(Cv2.ImRead("screenshot.png"));

for (int i = 0; i < 5; ++i)
{
    Stack<Operation> solution = [];
    try
    {
        Console.WriteLine("round " + (i + 1));
        var task = Task.Run(() =>
        {
            solution.Clear();
            return Solver.RandomSolve(board, solution);
        });
        if (!task.Wait(TimeSpan.FromSeconds(3)))
        {
            Console.WriteLine("Solving timed out.");
            throw new TimeoutException();
        }
        else if (task.Result)
        {
            Console.WriteLine("Solution found:");
            Console.WriteLine(board);
            foreach (var op in solution.Reverse())
            {
                Console.WriteLine(op);
                Console.WriteLine(board.IsValid(op));
                await Executor.DoOperation(op, board);
                int cnt = board.RunOperation(op);
                await Task.Delay(500*cnt);
                Console.WriteLine(board);
            }
            break;
        }
        else
        {
            Console.WriteLine("No solution found.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during solving: {ex.Message}");
    }
}