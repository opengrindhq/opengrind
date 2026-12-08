## Pattern

Two sorted lists that never overlap within themselves can be walked together, one index each, moving past whichever range ends first.

## Key insight

A range that ends first cannot meet any later range from the other list, since every later range starts after it. So after each comparison one range is finished, and only its index moves.

## Questions that lead there

1. When do two closed ranges share a number?
2. What does the shared part look like, in terms of the four numbers?
3. If you check every pair, how many comparisons is that with a thousand ranges in each list?
4. Both lists are in order. Once one range ends before another begins, can that range meet anything later?
5. After comparing two ranges, which one can you put aside?
6. Where does the walk stop?

## Traps

- **Moving the wrong index.** Ask: "Which range is still open to meet the next one?" Let them run `advance-trap`.
- **Dropping single-number meetings.** Ask whether a closed range includes its end. Let them run `touch-at-point`.
- **Forgetting that ranges can meet many others.** Ask how many shared parts one long range can have. Let them run `contained`.

## Prerequisites

- Comparing two numbers with max and min.
- Two indices moving through two sorted lists.
