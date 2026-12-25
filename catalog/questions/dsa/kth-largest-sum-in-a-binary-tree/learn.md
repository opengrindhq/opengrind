## Pattern

Walk the tree one level at a time to get one total per level. Then keep only the k largest totals, in a min-heap.

## Key insight

Once k totals at least as big are kept, a smaller total can never reach place k. So keep k totals, and let the smallest of them decide who gets in.

## Questions that lead there

1. Show `question`. How many totals does this tree have, and which one do we want?
2. While you add up one level, what can you collect for the next one? Show `level-totals`, then step through it.
3. Take one total. What could you count to find its place? Show `two-counts`, then step through it.
4. In that picture, 9 appears twice. Which places do the two 9s take?
5. A chain of 60,000 nodes has 60,000 levels. How much counting is that?
6. What would sorting the totals save? Which index holds place k?
7. Is it safe to drop repeated totals first? Show `dropped-repeat`, then step through it.
8. You have kept k totals, and a new one is smaller than all of them. Can it ever be the answer?
9. So which one of the kept totals does a new total have to beat?
10. What container always has that one in front? Show `keep-k`, then step through it.
11. What if the new total equals the front?

## Traps

- **Dropping repeats.** Ask: "Two levels have the same total. How many places do they take?" Let them run `repeat-level-sums`.
- **Ranking from the wrong end.** Ask: "Is place 1 the largest or the smallest?" Let them run `largest-of-three`.
- **Reading k as a level number.** Ask: "Does k name a level, or a place in the ranking?" Let them run `largest-of-three`.
- **Too few levels.** Ask: "What comes back when the tree is too shallow?" Let them run `too-few-levels`.
- **A max-heap.** Ask: "Which kept total should leave when a bigger one arrives?" Let them run `middle-pick`.
- **Totals in 32 bits.** Ask: "How large can one level's total get?" Let them run `value-cap`.

## Prerequisites

- Walking a binary tree one level at a time with a queue.
- What a min-heap keeps in front, and what adding and removing cost.
