## Try every split of the stones

The frog wants short jumps, so it wants to land on many stones. But a stone used on the way out is gone on the way back. The two trips compete for the same stones.

Think of the whole trip as two paths, one out and one back. Both use the first and the last stone. Each stone in the middle can be on one of them, or on neither.

Leaving a stone out of both paths never helps. Adding it to a path cuts one jump into two shorter ones. So we give every middle stone to one path or the other, and the only choice is which.

The simplest way is to try every choice. For each one, find the longest jump on the two paths. That is its cost. Keep the smallest cost.

The picture below does this for the first example. Two middle stones can be shared in four ways, one to a step.

<figure data-figure="every-split"></figure>

It is correct, because every way to share the stones is tried. But each extra stone doubles the number of ways. With 30 stones there are already more than 268 million. That is O(n × 2ⁿ) time, and O(n) space for the two paths.

## Largest gap to the stone two places back

Some jumps can't be avoided, however the stones are shared. The next picture shows why, on three neighbouring stones of the third example.

<figure data-figure="middle-stone"></figure>

Only one trip can land on the middle stone. The other has to jump over it, from the first of the three or earlier, to the third or later. So its jump is at least as long as the distance between the two outer stones.

This holds for every three neighbours in the list. The cost can never be less than the largest distance between two stones that sit two places apart.

Can the frog do that well? Yes: give the middle stones to the two trips in turn. Each trip then takes every other stone, so its jumps go over one stone at a time.

The picture below measures those jumps on the third example. Watch each jump over a middle stone land on one of the two trips.

<figure data-figure="two-back"></figure>

The distances are 3, 5, 5 and 5, so the answer is 5. We only need the distances, so the code never builds the trips.

### Why nothing is missed

No trip can cost less than the largest of these distances, because every middle stone forces a jump over it. Taking stones in turn costs exactly that much, so it is the best possible.

Two jumps in that plan go over no stone. One joins the first two stones, and one joins the last two. Each is part of a longer jump the other trip makes, so neither can set the cost.

With only two stones there is no middle stone. The frog makes the same jump twice, and the answer is its length. That is why `longest` starts at the first gap.

The tempting mistake is to take the largest gap between neighbours. On `stones = [0, 1, 2, 20]` that gives 18. One trip can jump from 2 to 20, but the other can't use 2 again. It has to start from 1 or earlier, so the answer is 19.

### Cost

The loop does one subtraction for each stone from the third on, so this is O(n) time. It keeps only the longest jump so far, so it is O(1) space.
