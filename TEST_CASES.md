# Test Case Sheet: Secant Method Calculator

For all three tests, leave **Iteration** blank, set **Decimal Places** to 6, and leave the rounding box unchecked.

| Test | f(x) | x1 | x2 | Error type | Tolerance | Basis | Expected root |
|---|---|---|---|---|---|---|---|
| 1 | `x^3 - x - 2` | 1 | 2 | Absolute | 0.001 | y_new - y_old | **1.521380** |
| 2 | `exp(-x) - x` | 0 | 1 | Relative (%) | 0.01 | x_new - x_old | **0.567143** |
| 3 | `cos(x) - x` | 0 | 1 | Relative (%) | 0.01 | x_new - x_old | **0.739085** |

## Test 1: Polynomial

The **Load Sample** button fills in these inputs.

| k | x1 | x2 | xnew | f(x1) | f(x2) | f(new) | Ea | Ea <= 0.001 |
|---|---|---|---|---|---|---|---|---|
| 0 | 1.000000 | 2.000000 | 1.333333 | -2.000000 | 4.000000 | -0.962963 | N/A | N/A |
| 1 | 2.000000 | 1.333333 | 1.462687 | 4.000000 | -0.962963 | -0.333339 | 0.629624 | No |
| 2 | 1.333333 | 1.462687 | 1.531169 | -0.962963 | -0.333339 | 0.058626 | 0.391965 | No |
| 3 | 1.462687 | 1.531169 | 1.520926 | -0.333339 | 0.058626 | -0.002693 | 0.061320 | No |
| 4 | 1.531169 | 1.520926 | 1.521376 | 0.058626 | -0.002693 | -0.000020 | 0.002673 | No |
| 5 | 1.520926 | 1.521376 | 1.521380 | -0.002693 | -0.000020 | 0.000000 | 0.000020 | Yes |

First iteration by hand:

```
f(1) = 1 - 1 - 2 = -2
f(2) = 8 - 2 - 2 = 4
xnew = 2 - 4(1 - 2) / (-2 - 4) = 2 - 0.666667 = 1.333333
```

## Test 2: Exponential

| k | x1 | x2 | xnew | f(x1) | f(x2) | f(new) | Re (%) | Re <= 0.01 |
|---|---|---|---|---|---|---|---|---|
| 0 | 0.000000 | 1.000000 | 0.612700 | 1.000000 | -0.632121 | -0.070814 | N/A | N/A |
| 1 | 1.000000 | 0.612700 | 0.563838 | -0.632121 | -0.070814 | 0.005182 | 8.665860 | No |
| 2 | 0.612700 | 0.563838 | 0.567170 | -0.070814 | 0.005182 | -0.000042 | 0.587472 | No |
| 3 | 0.563838 | 0.567170 | 0.567143 | 0.005182 | -0.000042 | -0.000000 | 0.004770 | Yes |

First iteration by hand:

```
f(0) = 1 - 0 = 1
f(1) = 0.367879 - 1 = -0.632121
xnew = 1 - (-0.632121)(0 - 1) / (1 + 0.632121) = 1 - 0.387300 = 0.612700
```

## Test 3: Trigonometric

Angles are in radians.

| k | x1 | x2 | xnew | f(x1) | f(x2) | f(new) | Re (%) | Re <= 0.01 |
|---|---|---|---|---|---|---|---|---|
| 0 | 0.000000 | 1.000000 | 0.685073 | 1.000000 | -0.459698 | 0.089299 | N/A | N/A |
| 1 | 1.000000 | 0.685073 | 0.736299 | -0.459698 | 0.089299 | 0.004660 | 6.957179 | No |
| 2 | 0.685073 | 0.736299 | 0.739119 | 0.089299 | 0.004660 | -0.000057 | 0.381584 | No |
| 3 | 0.736299 | 0.739119 | 0.739085 | 0.004660 | -0.000057 | 0.000000 | 0.004634 | Yes |

## Error handling checks

Use a tolerance of 0.001 for each.

| Case | f(x) | x1 | x2 | Expected message |
|---|---|---|---|---|
| Empty equation | *(blank)* | 0 | 1 | Please enter a function f(x). |
| Missing `*` | `2x - 4` | 0 | 1 | Implicit multiplication is not supported (e.g., use '2*x' instead of '2x'). |
| Zero denominator | `x^2 + 1` | -1 | 1 | Secant division by zero at iteration k = 0: f(x1) - f(x2) = 0. |
| Invalid logarithm | `ln(x)` | 0 | 1 | Logarithm of non-positive number in f(x). |
