## Try every start

Take each position as a start. From there, add the cost of one letter at a time, and stop when the running total goes over the budget. Each stretch that fits is a candidate, and the longest one wins. This is correct, since every stretch is checked. But with a hundred thousand letters there are about five billion stretches to add up in the worst case: O(n^2) time, O(1) space.

## Slide a window

Keep a window of positions, with a running total of its costs. Each step, add the letter on the right to the total. If the total is over budget, remove the letter on the left from the total and move the left end forward. Keep going until the total fits again. Then the window is the longest stretch that ends at the current position, so record its length.

On `monkey` and `moneyy` with a budget of 6, the costs are `0, 0, 0, 6, 20, 0`:

| Right | Window | Total | Action |
|---|---|---|---|
| 0 | `m` | 0 | fits, length 1 |
| 1 | `mo` | 0 | fits, length 2 |
| 2 | `mon` | 0 | fits, length 3 |
| 3 | `monk` | 6 | fits, length 4 |
| 4 | `monke` | 26 | over: drop m, o, n, k, then e, leaving the window empty |
| 5 | `y` | 0 | fits, length 1 |

The best length is 4.

Each letter joins the window once and leaves it at most once, so the work is O(n) time. Only a few counters are kept, so the space is O(1).
