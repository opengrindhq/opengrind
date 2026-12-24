## Pattern

Repeat a simple step, then ask what the step never changes. That can give the final result without the steps.

## Key insight

A round only ever takes away nines. So with nine numbers to a row, the number stays in its column, and the answer is the top number of that column.

## Questions that lead there

1. Show `question`. What does one round do to this number?
2. How would you do a round in code, and when do you stop? Show `by-hand`, then step through it.
3. How many digits can the largest input have, and how many rounds can it need?
4. In 4096, what is the 9 worth, and what does the total count it as? Show `what-a-round-loses` and step to the losses.
5. What do all the losses have in common? Why is that true for a digit in any place? Step to the end of `what-a-round-loses`.
6. Write the numbers from 1 with nine to a row. Where does a round move a number? Show `same-column`, then step through it.
7. Which row do the rounds stop in, and why?
8. How would you find the column of `num` without any round? Show `read-column`, then step through it.
9. What happens with 99, and with 0? Show `last-column`, then step through it.
10. Is this faster in a way you would notice? What do you gain?

## Traps

- **Stopping after one round.** Ask: "Does one round always leave a single digit?" Let them run `two-rounds`.
- **Stopping at 10.** A loop that runs only while the number is above 10 returns 10. Let them run `ten-itself`.
- **Forgetting to take 1 away first.** Ask what the remainder of the number itself is for a multiple of 9. Let them run `nine-multiple`.
- **Forgetting zero.** Ask what `(0 - 1) % 9` is in their language. Python says 8, others say -1. Let them run `zero-input`.

## Prerequisites

- Digits and what each is worth in its place.
- Division with a remainder, and the `%` operator.
