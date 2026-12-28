## Pattern

Find the boundary between two sorted runs, then merge them from copies with one index in each.

## Key insight

The values drop at most once, and that drop is where the second run starts. After that, the smallest value left is always at the front of one of the two runs.

## Questions that lead there

1. Show `question`. How would you do it with no cleverness at all?
2. What do we know about this array that a general sort is never told?
3. Inside one run, can a value be lower than the one before it? So what does a drop tell you? Show `find-drop`, then step through it.
4. Can there be a second drop? What if there is no drop at all?
5. Now you have two sorted runs. Where can the smallest value of all be?
6. You write that value at the front of `arr`. What was there before? Show `no-copy`, then step through it.
7. What could you do before the first write, so that nothing gets lost?
8. Show `merge`, then step through it. Why is it enough to compare two values at each step?
9. One run is used up. What do you do with the rest of the other?

## Traps

- **Cutting at the middle.** It passes the first example, whose runs have the same length. Let them run `uneven-split-trap`, then ask whether the right half is in order.
- **Writing before copying.** Let them run `example-1`. Ask where the 3 went.
- **Forgetting the rest of the first run.** The loop stops as soon as one run is used up. In `lone-tail` that happens after a single write, with the whole first run still waiting.
- **Treating equal neighbours as a drop.** In `example-2` the first two values are equal. Cutting there leaves a second piece that is not in order.
- **Expecting a drop every time.** A scan that only stops at a drop runs off the end of `example-3`, which never drops.
- **Building a new list and never writing it back.** The function returns nothing, so the array it was given must change. Running `example-1` shows it unchanged.

## Prerequisites

- Arrays, and a loop with an index in each of two lists.
- What a sort costs, O(n log n), and why one pass is cheaper.
