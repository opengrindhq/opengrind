Given a whole number `n`, add up the greatest common divisor of every pair `(i, j)` with `1 <= i < j <= n`. The greatest common divisor of two numbers is the largest whole number that divides both of them.

Each pair is counted once. The pair `(i, j)` is never counted again as `(j, i)`, and a number is never paired with itself. If `n` is 1 there are no pairs, so the answer is 0.

Each call handles one value of `n`. Return the total as an integer.

## Constraints

- `1 <= n <= 5000`
