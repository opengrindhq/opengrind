## Pattern

Greedy, one place at a time: take the largest digit that is still safe, and never go back.

## Key insight

An earlier digit outweighs every later one. So each hidden digit, from left to right, takes the largest value that can still end up in a real time.

## Questions that lead there

1. Show `question`. Which hours are real, and which minutes?
2. How would you find the latest time with no cleverness at all? Show `count-down`, then step through it.
3. How many real times are there in a day? So how long can that search get?
4. Take two times that differ in the first digit. Can the later digits change which one is later?
5. So which hidden digit should we settle first? Show `all-hidden` at its start.
6. With everything hidden, what is the largest first digit of an hour? What does that leave for the second? Step through the hour.
7. Do the minute digits depend on the hour, or on each other? Step through the rest.
8. Now the second hour digit is given as 4. Can the first still be 2? Show `known-second`, then step through it.
9. Why does no step ever need to be undone?

## Traps

- **Always writing 2 for the first hour digit.** Ask: "The next digit is 7. Which hour did you just make?" Let them run `hour-units-high`.
- **Allowing a 2 only when the next digit is 0 to 3.** That forgets a next digit that is hidden too. Let them run `example-1`.
- **Writing 9 for the second hour digit after a 2.** Ask what the last hour of the day is. Let them run `two-hour-minute-hidden`.
- **Writing 9 for the first minute digit.** Ask when a minute turns into a new hour. Let them run `minutes-tens-single`.

## Prerequisites

- Reading and changing single characters of a string.
- Hours run from 00 to 23 and minutes from 00 to 59.
