## Pattern

Choose greedily among spans. Take the choice that keeps the most room for the spans that come after it.

## Key insight

Shoot at the earliest right end among the balloons still unburst. That shot bursts every balloon that is still reachable from that point. No other point can reach more of the balloons that start later, because a later shot misses any balloon that ends before it. Sort by right end and one pass finishes the job.

## Questions that lead there

1. How many balloons can one arrow burst? Describe the shot that bursts the most.
2. Pick a balloon that is still unburst. Where could you shoot to burst it? Is one spot better than another?
3. Think about where the other balloons start. Which spot reaches the most of the balloons that come later?
4. If you shoot at a balloon's right end, which other balloons does the shot also burst?
5. After that shot, which balloon is the first one still unburst?
6. In what order would you need to look at the balloons to find that balloon quickly?

## Traps

- **Treating touching balloons as separate.** Ask: "If one balloon ends at 2 and the next starts at 2, can one arrow burst both?" Let them run `touching-pair`.
- **Merging spans into one.** Ask: "Can one arrow burst three balloons whose spans overlap in a chain, when no single point is shared by all three?" Let them run `chain-of-overlaps`.

- **Sorting with a subtraction.** Ask: "What is the difference between the largest and the smallest possible end, and does it fit in 32 bits?" Let them run `extreme-ends-overlap`.

## Prerequisites

- Sorting by a key, and comparing the keys.
- Closed intervals, and checking whether a point lies inside one.
