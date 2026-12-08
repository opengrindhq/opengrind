## Pattern

Sorting to fix a bottleneck dimension (efficiency) combined with a priority queue (min-heap) to maintain top-k elements of the secondary dimension (speed).

## Key insight

Fixing which worker holds the lowest efficiency removes the variable minimum constraint. Sorting workers by efficiency descending allows every previously visited worker to qualify. A min-heap of size at most `k` then greedily retains the largest speeds in `O(log k)` time.

## Questions that lead there

1. The performance formula combines a sum and a minimum. How can you remove the dependency on the minimum?
2. If you sort workers by efficiency descending, what is true about all workers processed before worker `i`?
3. To maximize speed sum among available candidates with efficiency at least `eff[i]`, how many candidates should you pick?
4. What data structure allows adding an element and evicting the minimum speed in `O(log k)` time?
5. Why must modulo arithmetic only be applied after finding the maximum rather than during comparisons?

## Traps

- **Modulo during comparison.** Applying modulo before taking the maximum causes smaller raw numbers to overwrite larger true values. Caught by `modulo-comparison-trap`.
- **Greedy on speed.** Sorting by speed first can select an engineer with an efficiency of 1, collapsing total performance. Caught by `speed-first-trap`.
- **Single worker team.** Overlooking teams where k is 1 and n is 1. Caught by `single-worker-min`.

## Prerequisites

- Min-heaps and maintaining top-k elements.
- Greedy exchange arguments with sorted order.
- Safe 64-bit integer calculations before modular reductions.
