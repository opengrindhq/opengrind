Some boxes must be moved from a warehouse on the right bank of a river to a warehouse on the left bank. The two banks are joined by one bridge.

There are `k` workers, numbered from 0. Worker `i` has four durations, given in `time[i]` as `[right, pick, left, put]`. A worker on one trip does four steps in this order:

1. Cross the bridge to the right bank. This takes `right` minutes.
2. Pick up one box on the right bank. This takes `pick` minutes.
3. Cross the bridge back to the left bank. This takes `left` minutes.
4. Put the box down in the left warehouse. This takes `put` minutes.

After putting the box down, the worker is free on the left bank and can start another trip.

At the start, all `k` workers stand on the left bank. Exactly `n` boxes must be carried across. Only one worker can be on the bridge at a time, and these rules decide who uses it:

- Worker `a` is less efficient than worker `b` when `left[a] + right[a]` is larger than `left[b] + right[b]`. When the two sums are equal, the worker with the larger number is the less efficient one.
- When the bridge is free, a worker waiting on the right bank to cross back, holding a box, goes first. The least efficient of those workers crosses.
- If no worker is waiting on the right bank, the least efficient worker waiting on the left bank crosses to the right to pick up a box. This happens only while boxes remain that no worker has been sent for. Each worker sent right picks up exactly one box.
- A worker who finishes a step at minute `t` can act at minute `t`.
- If nobody can use the bridge yet, it stays free until the next minute when some worker finishes a step.

Return the minute at which the last box reaches the left bank. That is the minute the final crossing back ends.

## Constraints

- `1 <= n, k <= 10^4`
- `time.length == k`
- `time[i].length == 4`
- `1 <= time[i][j] <= 1000`
