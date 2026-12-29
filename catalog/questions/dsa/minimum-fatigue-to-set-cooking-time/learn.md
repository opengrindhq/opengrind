## Pattern

Simulation over a small set of choices: list every way to do the task, walk through each one to get its cost, and keep the cheapest.

## Key insight

Once the minutes are picked, the seconds, the keys and their order are all fixed. There are only 100 minute values, so we can try every one and add up the cost of the ones that fit.

## Questions that lead there

1. Show `question`. How would you type 150 seconds on this timer? Is there another way?
2. If I tell you the minutes, do you get to choose the seconds?
3. Which numbers of seconds can two digits show?
4. So which minute values work for 150 seconds? Show `ways` up to no minutes, then step through the rest as they answer.
5. Why can a time never have three ways?
6. Take one way, 1 minute 90 seconds. Which keys do you press, and do you press the zero in front?
7. When does a key cost a press alone, and when a move as well?
8. Which of the two ways is cheaper with the finger on 2? Show `walk`, then step through it.
9. Where must the finger be when you start on the second way?
10. What if we only allowed seconds under 60? Show `clock`, then step through it.

## Traps

- **Seconds under 60 only.** A clock never shows 60 seconds, but this timer can. Let them run `sixty-second-trap`: it gives 6 where 5 is possible.
- **Pressing the zeros in front.** Ask what the zero changes. Let them run `example-1`: with the zeros pressed it gives 20 and not 12.
- **Paying a move for the key under the finger.** Let them run `example-4`: the finger already rests on the first key of the cheaper way.
- **Leaving the finger where the first way ended.** Ask where a new attempt starts. Let them run `example-4`: it gives 12 where 9 is possible.

## Prerequisites

- Loops and integer division with a remainder.
- Splitting a number into its digits.
