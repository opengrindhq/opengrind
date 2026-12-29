## Pattern

Binary search on the answer, with a yes or no check that remembers every place a group can start.

## Key insight

Sort first, so groups are runs of neighbours. A limit works if the last group can start somewhere that is close enough, leaves at least k photos, and has a clean split before it.

## Questions that lead there

1. Show `question`. What makes one split better than another?
2. Two groups overlap, 1 with 4 and 3 with 7. Can you swap photos so neither error is worse? Show `untangle`.
3. So where do the photos of one group sit once the list is sorted?
4. Look only at the last group. If you know where it starts, what decides the error of the whole split?
5. How would you find the best start with no cleverness? Show `last-group`, then step through it.
6. How many starts is that for 10,000 photos?
7. Suppose someone hands you a limit. How would you check it in one walk? Show `fill-up`, and step until it says no to a limit that works.
8. What must the check remember, if no single rule for closing a group is safe?
9. For a group ending at this photo, how far back may it start? How late? Show `reach-back`, then step through it.
10. How do you know whether that stretch holds a 1 without reading all of it?
11. If a limit works, what about every larger one? Show `halve-limits`, then step through it.

## Traps

- **Filling every group to the limit.** Ask: "Which photo is left alone, and which group could have closed sooner?" Let them run `example-1`: it returns 5, not 3.
- **Cutting blocks of exactly k.** Ask whether a group may hold more. Let them run `fixed-blocks-trap`.
- **Letting the last group be too small.** The latest start is i minus k. Let them run `example-2` with i minus 1: every error drops to 0.
- **Checking only the farthest start.** One failing start proves nothing about the others. Let them run `example-1`.
- **Dropping a limit that works.** When the middle limit works, high moves onto it, not past it. Let them run `rising`.

## Prerequisites

- Sorting, and binary search on a sorted list.
- A table where each answer builds on earlier ones.
- Prefix sums: the total of a stretch as one running total minus another.
