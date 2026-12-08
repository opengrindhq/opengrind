## Try every run

Flipping a run changes the number of heads by the tails in the run minus the heads in the run. So for each run we can compute that change and keep the best one. Trying every start and end is correct, with O(n^2) time and O(1) space. For 100,000 coins that is billions of runs, which is far too slow. Remember that flipping nothing is allowed, so the best change is never below zero.

## Score and scan

Give each tails coin a score of +1 and each heads coin a score of -1. The gain from flipping a run is the sum of its scores. Scan left to right and keep `run`, the best sum of a run that ends at the current coin. If that sum drops below zero, a fresh run starting after this coin does at least as well, so reset it to zero. Track the largest `run` seen. The answer is the heads count plus that largest value.

On the row 0, 1, 0, 0, 1 there are 2 heads. The scores are +1, -1, +1, +1, -1.

| Coin index | Score | run | best |
|---|---|---|---|
| 0 | +1 | 1 | 1 |
| 1 | -1 | 0 | 1 |
| 2 | +1 | 1 | 1 |
| 3 | +1 | 2 | 2 |
| 4 | -1 | 1 | 2 |

The best gain is 2, so the answer is 2 + 2 = 4. Flipping indices 2 and 3 gives that.

The scan does one step per coin: O(n) time and O(1) space.
