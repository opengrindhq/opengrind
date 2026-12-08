## Try every chip as the meeting position

Moving a chip by 2 is free, so a chip can reach any position an even distance away at no cost. A chip an odd distance away needs exactly one 1-step move, costing 1. So for a chosen target, the cost is the number of chips whose distance to it is odd.

Try each chip's own position as the target, count those chips, and keep the smallest total. With `n` chips this checks `n` targets against `n` chips, so it takes O(n²) time and O(1) space. With `n <= 100` that is fine, but it repeats the same counting for every target on the same side.

## Count odd and even positions

We can simplify the logic further. Since moving within the same parity costs nothing and moving between opposite parities costs 1 per chip:
- Moving all odd chips to an even position costs 1 per odd chip, for a total cost of `odd_count`.
- Moving all even chips to an odd position costs 1 per even chip, for a total cost of `even_count`.

To minimize the total expenditure, we should always move the smaller pile into the larger pile. The optimal cost is therefore `min(even_count, odd_count)`.

Walk through `position = [2, 4, 6, 8, 3]`:

| Chip index | Position | Parity |
|---|---|---|
| 0 | 2 | Even |
| 1 | 4 | Even |
| 2 | 6 | Even |
| 3 | 8 | Even |
| 4 | 3 | Odd |

Here, `even_count = 4` and `odd_count = 1`. Moving the single odd chip at position 3 to an even position costs 1, while moving the four even chips to an odd position would cost 4. The minimum cost is `min(4, 1) = 1`.

A single pass over `position` counts how many elements are odd. The entire computation runs in O(n) time and uses O(1) auxiliary space.
