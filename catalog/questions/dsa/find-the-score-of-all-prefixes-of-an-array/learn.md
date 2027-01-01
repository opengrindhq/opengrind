## Pattern

One walk that carries a running maximum and a running total, where each answer is the last answer plus one new value.

## Key insight

A conversion value never changes once its position is reached, because it looks only at values up to itself. So the next score is the last score plus one conversion value, and that value needs only the largest value so far.

## Questions that lead there

1. Show `question`. What is the conversion value at position 0? So what is the first score?
2. At position 1, which values may the largest value come from? What is the conversion value there?
3. How would you work out every score straight from the definition? Show `every-prefix`, then step through it.
4. Look at two rows of the grid, one above the other. What is the same, and what is new?
5. Look down one column. Why does the number never change as the prefix gets longer?
6. So if you have the last score, what do you need for the next one?
7. That new value needs the largest value so far. Do you have to walk back to find it?
8. Which two numbers do you carry from step to step? Show `one-walk`, then step through it.
9. At a new value, which of the two numbers do you update first, and why?
10. Could you find the largest value of the whole list first and save the trouble? Show `later-value`, then step through it.

## Traps

- **Using the largest value of the whole list.** Ask: "Does position 0 know about a value that comes later?" Let them run `rise-pair`.
- **Adding before raising the largest.** Ask whether a value counts in its own largest value. Let them run `example-2`: the conversion value at position 1 comes out as 8, not 12.
- **Recording the conversion value as the answer.** That leaves out the earlier positions. Ask what the score at position 1 has to add up. Let them run `example-1`.
- **A total in a 32-bit integer.** In C++ and Java it overflows. Let them run `limit-pair`, where the second score is just over 3 billion.

## Prerequisites

- Walking an array once with a variable carried from step to step.
- Finding the largest value of a list.
