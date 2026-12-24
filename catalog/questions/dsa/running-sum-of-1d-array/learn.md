## Pattern

A running total over one pass. The totals it writes down are the prefix sums of the list.

## Key insight

Each answer is the one before it plus one new number. So a single total, never set back, gives every answer with one addition each.

## Questions that lead there

1. Show `question`. What goes in the first box of the result? And the second?
2. How would you work out any one answer with no cleverness at all?
3. Show `every-row`, then step through it. What does each row share with the row above?
4. How many additions is that for 1,000 numbers?
5. You know the answer at position 499. What do you need for the answer at position 500?
6. So which number has to survive from one step to the next? What should it be before the first number?
7. Show `one-total`, then step through it. Why are the orange cells crossed out?
8. What happens to the total when the next number is negative? Show `restarted`, then step through it.
9. Do you add the number first, or write the total first?

## Traps

- **Writing before adding.** Ask: "Does the first answer include the first number?" Let them run `single-entry`.
- **Restarting at a negative number.** Ask: "Does a negative number erase the numbers before it, or only lower the total?" Let them run `mixed-signs`.
- **Setting the total to 0 inside the loop.** Each answer is then just its own number. Let them run `rising`.
- **Adding from the start every time.** The answers are right, so no test fails. Ask how many additions 1,000 numbers take that way: about half a million, against 1,000.

## Prerequisites

- Lists and a single pass over them.
- Keeping a value in a variable from one loop step to the next.
- Adding positive and negative integers.
