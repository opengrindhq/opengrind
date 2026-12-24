## Pattern

Trying every arrangement: when few candidates exist, write them all, drop the ones that break a rule, and keep the best.

## Key insight

Four digits in four slots make only 256 arrangements. The answer is the real time among them with the shortest wait, and a time that has passed today waits until tomorrow.

## Questions that lead there

1. Show `question`. Which digits may the new time use, and how often?
2. How would you find the next time by watching the clock? Show `walk`, then step through it.
3. Why can't this walk skip the answer? What is the most steps it can take?
4. Now start from the digits. How many choices does each of the four slots have, and how many arrangements is that?
5. Which of those are not on a clock? Show `every-time`, then step through it.
6. How do you work out how long until the clock shows a time? Show `closest-gap`, then step through it.
7. What does the subtraction give when the time has already passed today, as `11:11` has at `13:07`?
8. The given time is one of the arrangements too. How long until the clock shows it again?

## Traps

- **Checking only the minutes.** Ask: "When the minutes roll over, which digits does the new hour need?" Let them run `hour-changes-trap`.
- **Stopping at midnight.** Ask what the clock shows after `23:59`. Let them run `wrap-past-midnight`.
- **Giving the same time a wait of zero.** It then beats every other time. Ask how long until the clock shows it again. Let them run `example-1`.
- **Using each digit only once.** Ask whether `22:00` can be written from `20:48`. Let them run `example-2`.
- **Ending the walk one minute short of a full day.** With one repeated digit, only the last minute works. Let them run `all-one-digit`.

## Prerequisites

- Converting between hours with minutes and minutes since midnight.
- Loops inside loops.
