## Pattern

Try every possible answer when there are few of them, and keep the ones that pass a check. Here the check is a count of set bits.

## Key insight

The lit lights of a number are the ones in its binary form. So start from each real time, and count the ones of its hour and its minute. The time is an answer when they add up to the number of lights on.

## Questions that lead there

1. Show `question`. How do the lit lights give 1:01?
2. If two lights are on, how could you list every pair of lights once? Show `every-pair` up to the pairs, then step through it.
3. Why does the second light come only from the lights after the first?
4. Which pair of hour lights makes no real hour? Show the last step of `every-pair`.
5. Now start from the other end. How many different times can the watch show? Could you check them all?
6. Given one time, how do you find how many lights are on? Show `count-lights` with the binary digits, ask for the totals, then show them.
7. With two lights on and the hour at 1, how many lights must the minute have? What if the hour is 3, or 7?
8. Show `check-times`, then add an hour at a time. Before each hour, ask which minutes will turn green.
9. How is the hour written, and how is the minute written?

## Traps

- **Padding the hour.** The hour has no leading zero. Let them run `three-lights`, where the padded version prints 01:03.
- **Letting the hour reach 12.** Ask for the largest hour. Let them run `five-lights`, where a loop up to 12 adds 12:07.
- **Not padding the minute.** Printing 0:3 for 0:03 fails `example-1`.
- **Keeping a pair that is no time.** When choosing lights, hour lights 4 and 8 give 12:00. Let them run `example-1`.
- **Starting the minutes at 1.** Zero is a real minute. `no-lights` has one answer, 0:00, and this loop misses it.

## Prerequisites

- Binary numbers, and what each place is worth.
- Nested loops over a fixed range.
- Writing a number with a leading zero.
