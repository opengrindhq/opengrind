## Largest value, plus a run

Each round, take the largest value in the list. Then put back one more than it. That new value is now bigger than everything else in the list, because the value you took was the largest. So the next round takes it again, one bigger, and so on.

The picks therefore climb one step at a time, starting from the largest value `M`: `M, M + 1, M + 2`, up to `M + k - 1`. Their total is `k · M` plus `0 + 1 + ... + (k - 1)`, which is `k · M + k(k - 1) / 2`.

On the first example, `nums = [2, 9, 4]` and `k = 2`:

| Round | Largest now | Score added | List after the round |
|---|---|---|---|
| 1 | 9 | 9 | [2, 10, 4] |
| 2 | 10 | 10 | [2, 11, 4] |

The total is 19. The formula agrees: `2 · 9 + 2 · 1 / 2 = 18 + 1 = 19`.

Complexity: one pass finds the largest value, so the time is O(n). The formula needs a few numbers, so the extra space is O(1). Simulating each round would also work at these limits, since both `n` and `k` are at most 100, but it is not needed.
