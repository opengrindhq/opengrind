## Extend from each start

A run of neighbours has one sensible target: its tallest element. Nothing can be lowered, and going higher only costs more. The hard part is which run to pick, because one tall element makes every run around it expensive.

To price a run, compare two sums. If every element reached the tallest, they would add up to length × tallest. They add up to less now. The difference is the number of operations:

`cost = length × tallest − total`

The simplest way is to try every start. Stretch the run to the right, keep its tallest element and its total, and stop when the cost goes over `x`.

Stopping is safe, because a run never gets cheaper as it grows. A new element that is no taller adds its own gap to the cost. A taller one also raises the target for everyone else.

The picture below does this on the second example. Each cell of the grid is one run, and each step fills one row.

<figure data-figure="every-start"></figure>

Every run is priced or ruled out, so the answer is right. But when long runs fit, every start walks a long way. With 100,000 equal elements that is about 5 billion runs: O(n²) time, and O(1) space.

## Sliding window with a monotonic deque

The slow version throws away what it learned. Say the run from place 0 is already over budget. Every longer run from place 0 costs at least as much. So place 0 is finished for good, whatever comes next.

That means the left end never has to move back. Let the right end take in one element at a time. While the run is over budget, drop its left element. This is a sliding window: a run whose two ends only move right.

The picture below prices one run per step. Watch the grid: each red run rules out the rest of its row. Each blue run makes the shorter ones below it, in grey, not worth a look.

<figure data-figure="window"></figure>

### Finding the tallest without a search

The total is easy to keep: add what joins, subtract what leaves. The tallest is harder. When it leaves the run, which element is the tallest now? Searching the run each time would be slow again.

Most elements can never be the answer. When a new element joins, look at the ones before it that are no taller. They leave sooner than the new one, so we never need them as the tallest again. Throw them out.

What is left falls in height from front to back. The front is the tallest, and the next one is ready to take over. The picture below shows who is waiting. Watch the 2 in the second step: it takes over the moment the 7 leaves.

<figure data-figure="fronts"></figure>

This list is a monotonic deque: a double-ended queue, open at both ends, whose values stay in order. It holds positions, not values. So we can tell whether the element leaving the run is the front.

### Why nothing is missed

The left end moves only past starts that are over budget, and those stay over budget. So for each right end, the window is the longest run that fits. The best run ends somewhere, and we measure it when we get there.

The target must be the tallest element, not the last one. On `a = [9, 1, 1]` with `x = 0`, aiming for the last element returns 3. The answer is 2.

<figure data-figure="last-as-target"></figure>

### Cost

Each element joins the window once and leaves it at most once. The same is true of the deque. So all the steps add up to O(n) time, even though there is a loop inside the loop. The deque can hold every position when the values keep falling, so it is O(n) space.

Length × tallest can reach 10¹⁴, so use 64-bit integers for it and for the total.
