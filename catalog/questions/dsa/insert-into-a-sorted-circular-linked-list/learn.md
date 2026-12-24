## Pattern

One walk round a ring, asking each pair of neighbours which values could go between them.

## Key insight

The rising gaps take every value from the smallest to the largest. The one drop, from the largest back to the smallest, takes everything outside. So the first gap that takes the new value is a right place for it. If all the values are equal there is no drop, and any place works.

## Questions that lead there

1. Show `question`. The ring starts at 3. Where is its smallest value?
2. How would you check that a place is right with no cleverness at all? What does that cost if you try every place?
3. After an insert, which pairs of neighbours have changed?
4. So look at one gap. The values go from 4 up to 6. Which new values can go there?
5. The values fall from 6 to 1. Which new values can go there? How many gaps like this can one circle have?
6. Show `every-gap`, then step through it. At the end, is there any column with no cell filled in?
7. A new value is smaller than all the others. Which gap takes it? Show `at-the-drop`, then step through it.
8. What if the new value equals one side of a gap? Show `equal-refused`, then step through it.
9. What if every value in the circle is the same, and the new one is different? Show `no-drop`, then step through it.
10. How does the code get from the last position in the list back to the first?

## Traps

- **Forgetting the drop.** Ask which gap takes a value below every other one. Let them run `below-min-wrap`.
- **Taking any value at the drop.** Ask whether 2 can go between 4 and 1. Let them run `example-1`.
- **Strict comparisons.** Ask what happens when the new value equals a neighbour. Let them run `equal-in-the-middle`.
- **Leaving out the last gap,** then inserting after start. Ask which value follows the last one in the list. Let them run `example-4`.
- **No place after a full lap.** Ask what the code returns when all the values are equal. Let them run `all-equal-larger`.

## Prerequisites

- Lists, and one pass over them.
- The remainder operator, to go from the last position back to 0.
