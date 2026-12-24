## Pattern

Bit by bit: OR works on one binary place at a time, so solve each place on its own and add the costs.

## Key insight

The OR's digit in a place depends only on the digits of `a` and `b` there. Where `c` has a 0, every 1 must be flipped, which can cost two. Where `c` has a 1, one flip is needed only when neither number has a 1. Places don't affect each other, so the sum of the cheapest fixes is the answer.

## Questions that lead there

1. Show `question`. In which place does `a OR b` differ from `c`, and what would you flip?
2. If you flip a digit in one place, can the OR change in any other place?
3. So how can you split the problem? Show `columns` at its start.
4. Take a place where `c` has a 0. What must both digits be, and what can that cost?
5. Take a place where `c` has a 1. When is it free, and when does it cost a flip? Now step through `columns`.
6. Why can't a different plan beat the sum of the column costs?
7. How would you read one digit of a number without writing it out as text?
8. When can the loop stop? Show `stops-early`, then step through it.
9. How many places are enough for numbers up to 10^9?

## Traps

- **One flip for every place that differs.** Ask: "If both numbers have a 1 where c has a 0, how many digits must change?" Let them run `both-ones-cleared`.
- **Only adding missing 1s.** Ask: "What happens to a 1 that c doesn't have?" Let them run `missing-bit`.
- **Stopping when c runs out.** Ask: "Can the number a have a 1 above the highest 1 of c?" Let them run `one-high-bit`.

## Prerequisites

- Binary digits and their place values.
- Bitwise OR.
- Reading one digit with a shift and `& 1`.
