## Pattern

Digit DP: build numbers digit by digit, and count starts in groups instead of one by one.

## Key insight

Only the digit sum and the digit product decide whether a number is beautiful. Two starts below the limit that agree on both are finished by exactly the same digits. So count them as one group.

## Questions that lead there

1. Show `question`. Why do 40 and 44 count, but not 45?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers is that when the range runs from 1 to 999,999,999?
4. Suppose you could count from 1 up to any limit. How would that give you the range? Show `take-off`.
5. Now build a number from its first digit. Which last digits finish the start 12? And the start 21? Show `same-ending`.
6. Why are they the same digits? What do 12 and 21 have in common?
7. So what is worth keeping about a start, and what can you forget?
8. Count up to 22. Which first digits put a number below 22 for sure? Show `walk`, then step through it.
9. What may follow the start 2, which still matches the limit? Step on, and watch where 21 goes.
10. What should a zero in front do to the product?
11. How many groups can there be for a limit of 9 digits, next to a billion numbers?

## Traps

- **Multiplying in the zeros in front.** Then 11 looks like 011 with product 0, and it is counted. Let them run `no-answer-range` with both limits written in three digits. Nothing there is beautiful, but this code counts nine numbers.
- **Taking off the count up to l itself.** That drops l when l is beautiful. Let them run `starts-on-beautiful`.
- **Forgetting the limit itself.** It never drops below itself, so it is in no group. Let them run `example-4`, where 22 goes missing.
- **Treating product 0 as not beautiful.** Every sum divides 0. Let them run `zero-digit`.

## Prerequisites

- Maps from a pair of values to a count.
- Reading a number's digits from left to right.
