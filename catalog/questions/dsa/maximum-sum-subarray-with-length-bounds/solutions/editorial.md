## Add up every run

A run starts at day `i` and ends before day `j`. It is allowed when its length `j - i` is between `low` and `high`. The simplest method tries every start day and every allowed length, adds the days up from scratch, and keeps the largest total. That is correct, but in the worst case it does about n^3 / 6 additions, O(n^3) time and O(1) extra space. At 2000 days that is far too slow.

## Running totals

Let `prefix[k]` be the total of the first k days. The run covering days i to j - 1 then totals `prefix[j] - prefix[i]`, so each run costs constant work. For each end `j`, the allowed starts are the `i` values from `j - high` up to `j - low`, clipped at 0. Checking all of them is O(n^2) time and O(n) space, about 2 million checks at 2000 days. That passes the limits, but the linear method below is the answer to aim for.

## Slide the block

As the end day moves right, the block of allowed starts moves right too. We only need the start with the smallest `prefix` value in that block. Keep a deque of starts with increasing `prefix` values. When a new start arrives, drop older starts with a bigger or equal prefix, since the newer start is never worse and stays in the block longer. Drop starts from the front once they fall before the block. The front is the best start. Each start enters and leaves the deque once, so the pass is O(n) time and O(n) space.

On the first example, `profit = [2, -1, 4, -3, 5]` with `low = 2` and `high = 3`, the prefix values are `[0, 2, 1, 5, 2, 7]`. Below, "End j" means the run stops just before day j, so its last day is j - 1.

- End 2: starts {0}. Best total is 1.
- End 3: starts {0, 1}. The smallest prefix is 0 at start 0, so the total is 5. Best is 5.
- End 4: starts {1, 2}. The smallest prefix is 1 at start 2, so the total is 1. Best stays 5.
- End 5: starts {2, 3}. The smallest prefix is 1 at start 2, so the total is 7 - 1 = 6. Best is 6.

The answer is 6, the run of days 2 to 4.
