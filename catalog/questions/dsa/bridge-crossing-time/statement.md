Some boxes must be moved from the right bank of a river to a warehouse on the left bank. One bridge joins the two banks.

There are `k` workers, numbered from 0. Worker `i` has four durations in minutes, given in `time[i]` as `[right, pick, left, put]`. On each trip a worker does four steps in this order:

1. Cross the bridge to the right bank, in `right` minutes.
2. Pick up one box there, in `pick` minutes.
3. Cross the bridge back to the left bank with the box, in `left` minutes.
4. Put the box down in the warehouse, in `put` minutes.

After putting the box down, the worker is free on the left bank and can start another trip. Workers can pick up and put down at the same time as each other.

<figure data-figure="question"></figure>

At minute 0, all `k` workers stand on the left bank and `n` boxes wait on the right. Only one worker can be on the bridge at a time. Worker `a` is **less efficient** than worker `b` when `left[a] + right[a]` is larger than `left[b] + right[b]`. When the sums are equal, the worker with the larger number is less efficient.

Each time the bridge is free, these rules decide who crosses:

- If any workers wait on the right bank with a box, the least efficient of them crosses back.
- Otherwise, the least efficient worker waiting on the left bank crosses to the right. This happens only while fewer than `n` trips have started, because each trip brings back one box.
- If nobody can cross, the bridge stays free until someone can.

A worker who finishes a step at minute `t` can use the bridge at minute `t`.

Return the minute at which the last box reaches the left bank. That is when the last crossing back ends, before the box is put down.

## Constraints

- `1 <= n, k <= 10^4`
- `time.length == k`
- `time[i].length == 4`
- `1 <= time[i][j] <= 1000`
