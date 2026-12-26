## Pattern

Greedy, one position at a time: go from left to right, and at each open position write the largest digit that still leaves a valid time.

## Key insight

An earlier digit always counts for more than all the digits after it. Only the two hour digits limit each other, so look at both before writing the first. Every minute from 00 to 59 is allowed with every hour.

## Questions that lead there

1. Show `question`. What is the latest time this clock can show, and what is the earliest?
2. How many times does the clock show in all? How could you use that to find the answer without any clever rule?
3. Show `walk-back`, then step through it. Why can we stop at the first time that matches?
4. Which counts for more: a later hour, or a later minute? So which digit should be written first?
5. Show `both-open`, then step through it. Why is row 1 chosen, and why does the second digit stop at 1?
6. Show `second-digit-given` at its start. The second hour digit is 4. Which first digits give a real hour? Step through to check.
7. What if we write 1 in front without looking at the second digit? Show `always-one`, then step through it.
8. If the first hour digit is a given 0, how far can the second go? Show `zero-hour`, then step through it.
9. Does any hour ever rule out a minute? What does that say about the two minute digits?
10. Why can no other valid time be later than the one we built?

## Traps

- **Always writing 1 in the first hour digit.** Ask: "Is 13 an hour on this clock?" Let them run `one-first-digit-trap`.
- **Never writing 1 beside a given digit.** Ask: "Which hours that start with 1 are real?" Let them run `one-second-digit` and `tens-zero-open`.
- **Writing 9 in the second hour digit after a 1.** Ask: "What is the last hour before the clock starts again?" Let them run `one-hour-open`.
- **Writing 5 in the last minute digit.** Ask: "What is the last minute of an hour?" Let them run `zero-hour-open-minutes`.
- **Changing a digit that was given.** Ask: "Which characters may you replace?" Let them run `no-question-marks`.

## Prerequisites

- Reading a string one character at a time by its position.
- The hours and minutes a 12-hour clock shows.
