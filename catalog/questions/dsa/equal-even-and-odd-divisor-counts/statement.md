Each number `N` in a list gets its own split of divisors. Take every positive divisor of `N`, counting 1 and `N` itself. An even divisor goes into group A, and an odd divisor goes into group B. For each number, report true if the two groups end up the same size, otherwise false.

Return one true or false per number, in the same order as the input.

## Constraints

- `1 <= numbers.length <= 10^5`
- `1 <= numbers[i] <= 10^9`
