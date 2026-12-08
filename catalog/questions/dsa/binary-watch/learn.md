## Pattern

Try every possible answer in a small range and keep the ones that match a count. When the range is tiny, a direct check beats building answers from parts.

## Key insight

The lights on a watch are bits. The lit lights of an hour are the set bits of the hour's number, and the same for minutes. So a time is an answer when the set bits of its hour and minute add up to the number of lights on.

## Questions that lead there

1. How many distinct times can the watch show? Could you check each one?
2. For one time, how do you find how many lights are on, by looking at its numbers?
3. Does the hour's light count depend on the minute, or can you add them separately?
4. Which times have an hour from 1 to 9, and how should those be written?
5. What is the most lights any real time can use? Does that help with the largest input?

## Traps

- **Padding the hour.** `three-lights` has answers with hours from 1 to 9. The statement says those have no leading zero.
- **Letting the hour reach 12.** `five-lights` must not list 12:07, which a loop to 12 would add.
- **Forgetting the zero time.** `no-lights` has one answer, 0:00, and a loop that starts counting at one light misses it.

## Prerequisites

- Binary numbers and the idea of a set bit.
- Nested loops over a fixed range.
- Formatting numbers with leading zeros.
