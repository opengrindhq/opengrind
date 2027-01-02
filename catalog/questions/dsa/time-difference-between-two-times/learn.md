## Pattern

Modular arithmetic on a clock: turn each time into one number, subtract, and take the remainder after a whole day.

## Key insight

Write each time as minutes after midnight, and both times sit on one line. An end before the start is the same clock time one day later, so the remainder after 1440 minutes gives the time forward.

## Questions that lead there

1. Show `question`. How long is it from the start to midnight? And from midnight to the end?
2. How would you find the answer by moving the clock one minute at a time? How many moves could that take?
3. What makes `11:30pm` and `12:45am` hard to subtract as they are?
4. Show `convert` at its start. Why does 12 stand before 1 in the upper grid?
5. Step through it. What does `hour % 12` do to 11, and what does it do to 12?
6. What would `12:00pm` give? Point to its box in the grid.
7. Now both times are numbers. What does end minus start give for `5:00pm-4:00am`?
8. Show `wrap`, then step through it up to the red stretch. Which 4:00am did the subtraction find?
9. Which 4:00am do we want, and how many minutes later is it? Show the last step.
10. What happens to a gap that is already 0 or more when you take the remainder after 1440?

## Traps

- **Stopping at the subtraction.** An end earlier in the day gives a negative answer. Ask: "Can time run backwards?" Let them run `midnight-wrap-trap`.
- **Taking the size of the gap.** Dropping the minus sign measures the way back, 13 hours, not the way forward. Let them run `midnight-wrap-trap`.
- **Counting 12am as hour 12.** Then `12:45am` is 765 minutes after midnight, not 45. Let them run `example-2`.
- **Adding 12 to 12pm.** Noon becomes hour 24. Let them run `noon-to-late-morning`.
- **Adding a day when the times are equal.** A test of "end is not after start" turns 0 into 24. Let them run `example-3`.
- **Dividing with integers.** In C++ and Java, dividing by 60 and not 60.0 drops the part of an hour. Let them run `example-1`.

## Prerequisites

- Splitting a text at a character.
- The remainder operator, `%`.
- Hours and minutes: 60 minutes in an hour, 1440 in a day.
