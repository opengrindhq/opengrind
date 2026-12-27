## Pattern

Put each item in one fixed form, sort the items, then find the best stack ending at each item from the earlier ones. It is the longest increasing subsequence with heights added up in place of a count.

## Key insight

With each box written shortest side first, one box can sit on another exactly when all three sides fit in that order. The longest sides then meet, so every box can stand with its longest side up. After that, the tallest stack with a box on top is its longest side plus the tallest stack that can hold it.

## Questions that lead there

1. Show `question`. How many ways can one box be turned? Can the first box sit on the second?
2. How would you find the tallest stack with no cleverness at all? What makes that hopeless for 100 boxes?
3. Show `same-pair` up to the low stack. How tall is it? Could the same two boxes make a taller stack?
4. Show the longest sides up. Which sides met before, and which meet now?
5. If two boxes fit in some turn, do they still fit with sides matched from shortest to longest? Try the shortest sides first. Then show the sides in order.
6. So which side should always face up, and what is left to choose?
7. If you sort the boxes by shortest side, largest first, where are the boxes that could hold a given one?
8. Every stack has a box on top. If you knew the tallest stack for every earlier box, how would you work out this one's?
9. Show `best-on-top`, then step through it. Before each step, ask which boxes on the left can hold this one, and what the new best will be.
10. Must the new box be checked against every box in the stack below, or only the one it sits on?
11. Which column is the answer? Why isn't it the last one?

## Traps

- **Leaving a box as it was given.** Ask whether a box has to stay the way it came. Show as-given and step through it. Let them run `turn-to-stack`.
- **Checking only some sides after the sort.** Ask what the sort promises about the middle side. A version that skips it says 17 on `example-1`, and the answer is 15.
- **Asking for strictly larger sides.** Ask whether two boxes with the same sides can stack. Let them run `identical-boxes`.
- **Sitting on the nearest box that fits.** Ask which of the boxes that can hold this one has the tallest stack. Let them run `example-4`.
- **Returning the last value.** Ask whether the last box in the order has to be in the best stack. Let them run `mixed-five`.

## Prerequisites

- Sorting by one value, then by the next when the first is equal.
- The longest increasing subsequence, looking at every earlier value.
