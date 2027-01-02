## Pattern

Longest increasing subsequence in disguise. Replace each value of `arr` with its place in `target`, then find the longest strictly rising run of places. Keep the smallest end for each run length, and find each new place's spot with a binary search.

## Key insight

Fewest insertions means keeping the most values. The values in `target` are distinct, so each value of `arr` has at most one place there. Kept values follow the order of `target` exactly when their places rise. So the answer is the length of `target` minus the longest strictly rising run of places.

## Questions that lead there

1. Show `question`. Which values of target are already in arr? Can all of them stay where they are?
2. Each value of target is either kept or inserted. So what do we want to be as large as possible?
3. What must be true of the kept values, in both lists?
4. Show `shared`, then step through it. Before each step, ask which cell turns green and which cell it adds to. What happens on a row whose value is not in target?
5. How many cells is that for 100,000 values in each list?
6. The values in target are distinct. So how many places in target can one value of arr have?
7. Show `places`, then step through it. What must the places of the kept values do from left to right?
8. Two runs have the same length. One ends at place 1 and the other at place 2. Which would you rather keep, and why?
9. So keep one end for each length. How would you find where a new place goes?
10. Show `ends`, then step through it. Before each step, ask whether the place lowers an end, equals one or adds a length. Why does the second 6 change nothing?

## Traps

- **Letting an equal place extend the run.** Ask whether one value of target can be matched twice. Should the search find the first end larger than the place, or the first not smaller? Let them run `repeats-trap`.
- **Counting only the values of target missing from arr.** Ask whether having every value is enough. Let them run `example-2`, where nothing is missing but four values are inserted.
- **Matching target from its first value, waiting for each one in turn.** Ask what happens while it waits for a value that never comes. Let them run `example-1`.
- **Looking up a value of arr that target doesn't hold.** It has no place, so it must be skipped. Let them run `single-miss`.

## Prerequisites

- Hash maps.
- Binary search for the first item not smaller than a value, in a sorted list.
- Longest increasing subsequence helps, but the lesson can build it.
