## Pattern

A walk from the right with a stack of values that wait for a bigger one on their left. It is called a monotonic stack, because its values stay in order.

## Key insight

A value can be the middle one as soon as a bigger value stands on its left. Keep only the largest such value. The first value further left that is below it completes the pattern.

## Questions that lead there

1. Show `question`. Which of the three values must be the lowest, and where must it stand?
2. How would you find such a triple with no cleverness at all? Show `every-triple`, then step through it.
3. Roughly how many triples is that for 200,000 values?
4. Fix the high value. Which value before it is the best low one, and why?
5. Show `middle-scan`, then step through it. What work does each row of the grid repeat?
6. Now walk from the right instead. When you meet a bigger value, what do you know about the smaller ones you have passed?
7. Two values both have a bigger value on their left. Which one is worth keeping?
8. Which passed values still wait for a bigger one, and which of them do you check first? Show `best-middle`, then step through it.
9. Why can the shading only rise?
10. How many times can one value go on the stack, and come off? Show `skipped-pairs`, then step through it.

## Traps

- **Using the smallest value anywhere.** Ask: "Must the low value come before the high one?" Let them run `min-after-trap`.
- **Taking the largest value as the high one.** Ask whether the high value has to be the biggest in the list. Let them run `max-middle-trap`.
- **Keeping the smallest popped value.** Ask which of two middle values leaves more room for a low one. Let them run `two-middles`.
- **Accepting a low value equal to the middle one.** Ask whether 2 is strictly above 2. Let them run `equal-low-trap`.
- **Popping a value equal to the new one.** Ask whether an equal value can be its high value. Let them run `equal-high-trap`.

## Prerequisites

- Nested loops, and counting how many triples a list of a given size has.
- Stacks: pushing, popping and reading the top.
