## Score every run

Any run of `minutes` consecutive minutes can be the calm one. For each run, the happy visitors are the visitors of every calm minute outside the run, plus every visitor inside it. Check each run, keep the best total, and you have the answer. It is correct, but it does a full pass for every run: O(n × minutes) time, O(1) space.

## Slide the run one minute at a time

Think about what changes when the run moves one minute to the right. One minute joins at the right end and one minute leaves at the left end. Every other minute stays in or out.

The calm minutes outside the run never change, so add them once, up front. Keep a running gain: the visitors of the grumpy minutes inside the current run. A move adds the new minute's visitors if it is grumpy, and takes away the old minute's visitors if it was grumpy. Track the best gain over all full runs. The answer is the calm total plus that best gain.

Walk through example 1, with `customers = [4, 1, 3, 0, 2]`, `grumpy = [1, 0, 1, 1, 0]` and `minutes = 2`. The calm minutes are 1 and 4, worth 1 + 2 = 3.

| Run ends at minute | Run covers | Gain | Best gain |
|---|---|---|---|
| 1 | minutes 0 and 1 | 4 | 4 |
| 2 | minutes 1 and 2 | 3 | 4 |
| 3 | minutes 2 and 3 | 3 | 4 |
| 4 | minutes 3 and 4 | 0 | 4 |

The best gain is 4, so the answer is 3 + 4 = 7.

Each minute is added once and removed at most once, so the time is O(n) and the space is O(1).
