# Secant Method Calculator

A Windows desktop app that finds a root of f(x) = 0 using the Secant Method. It shows every iteration in a table and plots the function. Built with C#, .NET 8 and Windows Forms.

**Author:** John Paulo C. Javier

The secant formula and the equation parser are written from scratch. No built-in solver is used. The only external library is [ScottPlot](https://scottplot.net/), which draws the graph.

## Screenshots

**Solved sample problem: `x^3 - x - 2`**

![Main window showing the inputs, iteration table, graph and root 1.521380](screenshots/main.png)

**Secant line for a selected iteration (k = 1)**

![Graph showing the secant line for iteration 1](screenshots/secant-line.png)

**Relative error: `exp(-x) - x`**

![Iteration table using relative error, with root 0.567143](screenshots/relative-error.png)

**Error message for invalid input: `2x - 4`**

![Popup saying that implicit multiplication is not supported](screenshots/error-message.png)

## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), or Visual Studio 2022 (17.8 or later) with the **.NET desktop development** workload
- Internet connection for the first build, so NuGet can download ScottPlot

## How to run

### Option A: Visual Studio

1. Clone the repository, or choose **Code > Download ZIP** on GitHub and extract it.
2. Open `SecantMethodNumSolJavier.sln`.
3. Press **F5**. ScottPlot is restored automatically on the first build.

### Option B: Command line

```
git clone https://github.com/jjavier556868/SecantMethodNumSol.git
cd SecantMethodNumSol
dotnet run --project SecantMethodNumSolJavier
```

## How to use

1. Click **Load Sample**, or type your own inputs (see the table below).
2. Click **Solve**.
3. Read the root, the iteration table and the graph. The row that meets the tolerance is highlighted in green.
4. Click a table row to draw that iteration's secant line on the graph.
5. Use **Copy Root** or **Export CSV** to save the result, and **Clear** to start over.

| Input | Meaning |
|---|---|
| f(x) | The equation, written as f(x) = 0 without the "= 0" |
| x1, x2 | The two initial guesses |
| Error type | Absolute Error (Ea) or Relative Error in percent (Re) |
| Ea / Re | The error tolerance. For relative error, type a percent: `0.01` means 0.01% |
| Iteration | Maximum number of iterations. Optional; if blank, the app stops at the tolerance, or after 1000 iterations |
| Basis for Computing Error | Compare successive f(x) values or successive x values |
| Decimal Places | Digits shown, 0 to 15 (default 6) |
| Use actual rounded value | If checked, x and f(x) values are rounded before the next iteration |

### Writing equations

- Operators: `+  -  *  /  ^` and parentheses
- Functions: `sin cos tan exp sqrt abs ln log log10` (`log` is the natural log; angles are in radians)
- Constants: `e`, `pi`
- Multiplication must be explicit: `2*x`, not `2x`

## Method

```
xnew = x2 - f(x2) * (x1 - x2) / (f(x1) - f(x2))
```

After each iteration, x1 takes the value of x2, and x2 takes the value of xnew.

| Error type | Formula using x values |
|---|---|
| Absolute | abs(xnew - xold) |
| Relative (%) | abs((xnew - xold) / xnew) * 100 |

The f(x) basis uses the same formulas with f(xnew) and f(xold). Iterations are numbered from k = 0, and k = 0 has no error value because there is no earlier xnew to compare with.

The app reports a root only when the error meets the tolerance **and** abs(f(xnew)) is at most 0.01. It also stops successfully if it lands exactly on a root.

## Error handling

The app shows a message instead of crashing for:

- empty or non-numeric fields
- invalid equations, such as `2x`, a missing parenthesis or an unknown function
- division by zero, including f(x1) - f(x2) = 0
- logarithms or square roots of invalid values
- divergence, oscillation, or reaching the iteration limit

## Test cases

See [TEST_CASES.md](TEST_CASES.md) for sample inputs with expected answers.

## Project structure

| Path | Purpose |
|---|---|
| `Solvers/SecantSolver.cs` | Secant Method, error computation and stopping rules |
| `Solvers/ExpressionEvaluator.cs` | Reads and evaluates f(x) |
| `Models/` | Data for each iteration and the final result |
| `UI/` | Iteration table, graph, equation preview and CSV export |
| `Form1.cs` | Main window: reads inputs, calls the solver, shows results |

All paths are inside the `SecantMethodNumSolJavier/` folder.
