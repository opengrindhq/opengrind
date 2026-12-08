## Try every group of strings

Go through the strings in order. For each one, branch twice: leave it out, or take it if it still fits both budgets. The branches cover every group that fits, and the largest count reached is the answer.

This is correct, but there are 2 to the power L groups for L strings, so the time is O(2^L × s), where s is the length of the longest string. It is only practical for a handful of strings.

## Keep the best count for every pair of budgets

Let `best[z][o]` be the most strings that fit into z zeros and o ones. At the start every cell is 0. For each string with `zeros` zeros and `ones` ones, the best count for a budget pair `(z, o)` either stays as it is, or becomes one more than the best count for the smaller budget `(z - zeros, o - ones)`. Take the larger of the two.

The order matters. Walk z and o from the largest down, so the cells a string reads are still the values from before that string. Then the string is counted at most once.

Take example 1, `["0", "1", "01"]` with m = 1 and n = 1. Start with all four cells at 0.

- The string `0` (one zero): the cell for (1, 0) becomes 1 and the cell for (1, 1) becomes 1.
- The string `1` (one one): the cell for (1, 1) reads (1, 0), which is now 1, so it becomes 2.
- The string `01` (one zero, one one): the cell for (1, 1) reads (0, 0), which gives 1. That is less than 2, so the cell stays at 2.

The answer is `best[1][1]` = 2.

The time is O(L × m × n) and the space is O(m × n).
