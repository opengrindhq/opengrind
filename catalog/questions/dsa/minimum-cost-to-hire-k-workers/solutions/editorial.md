## Try every worker as the highest-rate member

Give each worker a rate: wage divided by quality. A group paid at some rate `R` pays each member `R` times their quality, and that covers every member's wage only when every member's own rate is at most `R`. So the cheapest group, with its highest rate `R`, is found by taking the worker with the highest rate in it as the one who sets `R`.

For each worker `c`, use that worker's rate. Keep everyone whose rate is at most it, sort their qualities, and take the `k` smallest. The cost is that rate times their sum. Keep the cheapest over all workers.

This is correct, and it costs O(n^2 log n) time. For 10,000 workers that is far too slow.

## Sweep by rate with a max-heap of qualities

Sort the workers by rate, lowest first. Sweep upward. When worker `i` is reached, every worker already swept has a rate no higher than `i`'s, so the whole group can be paid at `i`'s rate.

Keep the `k` smallest qualities seen so far in a max-heap, along with their total. Adding a worker means pushing their quality. When the heap holds more than `k`, remove the largest quality, because it costs the most to keep. Whenever the heap holds exactly `k`, the cost is the current rate times the total.

Walk through example 1, qualities `[4, 6, 3]` and wages `[12, 9, 3]`, with `k = 2`. The rates are 3, 1.5 and 1, so the sweep order is worker 2, worker 1, worker 0. After worker 2, the heap holds one quality. After worker 1, it holds 6 and 3, total 9, at rate 1.5: cost 13.5. After worker 0, the heap holds 6, 4 and 3, which is too many, so 6 leaves. It holds 4 and 3, total 7, at rate 3: cost 21. The cheapest is 13.5.

Sorting costs O(n log n), and each worker causes at most one push and one pop, so the whole pass is O(n log n) time and O(n) space.
