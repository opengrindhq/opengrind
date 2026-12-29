## Pattern

Dynamic programming over the parts of an expression, with two stacks to join the parts in the right order.

## Key insight

Keep two costs for every part: the fewest changes to make it 0 and the fewest to make it 1. The two sides of an operator share no characters. So the costs of the whole follow from the costs of its sides, with the operator kept or changed.

## Questions that lead there

1. Show `question`. What is the value now, and what would one change to the first digit do?
2. How would you find the answer with no cleverness at all? How many versions of the string is that?
3. Take only `1&0`. What are all the ways to make it 1?
4. An `&` has to give 0. How many of its sides must be 0? And for an `|`?
5. If you may change the operator too, how many ways are there to get each value? Show `join` at its start and read the two middle rows.
6. Can a change on the left side affect the right side? So what may you do with their costs?
7. Step through `join`. At the second `|`, why is it cheaper to change it to an `&` when the part has to give 0?
8. In `1&(1|1)|1`, you have read `1&(`. Can you apply the `&` yet? What are you waiting for?
9. Where do the unfinished operators stay, and which of them is applied next? Show `waiting`, then step through it.
10. One part is left. Which of its two costs is the answer?
11. What if you forget that an `|` can become an `&`? Show `never-changed`.

## Traps

- **Never changing an operator.** Ask for the cheapest way to make `0|(1|1)` give 0. Let them run `or-of-zero-and-ones`: changing only digits returns 2, not 1.
- **Giving & a higher priority than |.** Here both have the same priority. Let them run `example-2`: applying every & first returns 1, not 2.
- **Letting every operator wait for the end.** A waiting operator must be applied when the next one arrives, or the string is worked out from right to left. Let them run `example-4`: it returns 1, not 2.
- **Forgetting that changing the operator costs one.** Let them run `example-1`: without the extra one, it returns 0.
- **Returning the wrong cost.** The answer is the cost of the opposite value. The other cost is always 0. Let them run `example-3`.

## Prerequisites

- What & and | give for each pair of digits.
- A stack: adding and taking only at the top.
