## Pattern

A sliding window over neighbours, with a monotonic deque that always knows the window's largest element.

## Key insight

Raising a run costs its length times its largest element, minus its total. That cost never falls as the run grows, so a start that is over budget once is finished for good.

## Questions that lead there

1. Show `question`. Pick any run. Which value should all its elements reach, and why not a higher one?
2. The run 2, 5, 5 adds up to 12. What would it add up to if all three were 5? So what does the run cost?
3. How would you find the best run with no cleverness at all? Show `every-start`, then step through it.
4. Why is it safe to stop a start at its first run over budget?
5. How many runs is that when all 100,000 elements are equal?
6. The run from place 0 is over budget at place 1. Can it fit again at any later place?
7. So what can you do with place 0, and must the left end ever move back? Show `window`, then step through it.
8. The total is easy to keep up to date. What goes wrong with the largest element when it leaves the run?
9. A 5 joins after a 2. Can that 2 ever be the run's largest again? Why not?
10. Which elements are worth keeping, and in what order do they end up? Show `fronts`, then step through it.
11. What goes wrong if the run is raised to its last element instead? Show `last-as-target`.
12. There is a loop inside the loop. Why is the whole thing still linear?

## Traps

- **Aiming for the last element instead of the largest.** Ask: "Which operation lowers the 9?" Let them run `drop-to-small-trap`.
- **Keeping one running largest that never goes down.** Ask what the largest is after the 7 leaves. Let them run `example-2`: this returns 1, not 3.
- **Removing the deque's front on every drop.** Only remove it when its position is the one leaving. Let them run `example-1`: this returns 3, not 2.
- **Sorting first.** The run must be neighbours in the given order. Let them run `many-answers`: sorting returns 3, not 1.
- **32-bit products.** Length times largest can reach 10¹⁴. Let them run `random-row` in C++ or Java.

## Prerequisites

- Arrays, and keeping a running total.
- A window with two ends that only move right.
- A double-ended queue: adding and removing at both ends in constant time.
