## Pattern

Enumeration over a small fixed range, with two independent parts counted on their own and multiplied.

## Key insight

The hour and the minute don't affect each other, so every hour that fits goes with every minute that fits. The two digits inside the hour do affect each other, so test the hour as a whole.

## Questions that lead there

1. Show `question`. Which hours could this be? Which minutes?
2. With no cleverness at all, how would you list everything a pattern could be?
3. Show `every-filling`, then step through it. Why is a whole row crossed out at once?
4. What shape is left at the end? Why does no row in it have a gap?
5. So what two numbers are enough to get the answer?
6. How would you find out how many hours fit, without building any strings?
7. When does one hour fit the two characters of the pattern?
8. Show `two-counts`, then step through it. What do you do with the two counts at the end?
9. How many values are tested when all four digits are hidden? And when none are?

## Traps

- **Ten choices for every question mark.** Ask: "Can an hour start with 2 and end in 7?" Let them run `trap-hour-limit`.
- **A limit for each digit on its own.** Three choices for the first hour digit is wrong when the second is 9. Let them run `trap-late-hour`.
- **Counting hour 24.** The loop must stop after 23. Let them run `hour-ones-open`.
- **Counting minute 60.** The loop must stop after 59. Let them run `hour-fixed`.
- **Adding the two counts.** Ask how many times one hour gives, then how many two hours give. Let them run `example-2`.

## Prerequisites

- Loops over a range of numbers.
- Reading the characters of a string by position.
- Getting the tens digit and the ones digit of a number.
