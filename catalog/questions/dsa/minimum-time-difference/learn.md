## Pattern

The closest pair on a circle: put the values in order, compare neighbours, and join the last to the first. With few possible values, a flag for each one replaces the sort.

## Key insight

A gap that passes over another time is made of two gaps, neither longer than it, so only neighbours on the clock need comparing. The last time and the first are neighbours too, through midnight. A day has only 1440 minutes, so flags put the times in order with no sort.

## Questions that lead there

1. Show `question`. How would you turn a time into a number you can subtract?
2. Take two of the times. How many ways round the clock join them, and what do the two add up to?
3. How would you find the closest pair with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 20,000 times?
5. Show `neighbours-only`, up to the gap that passes over a time. Can that gap be the smallest? Why not?
6. So which pairs are left? Now show the gaps between neighbours.
7. How do you get neighbours side by side in a list? Which pair is still far apart there?
8. Show `neighbours`, then step through it. What is the orange stretch?
9. How many different times can a day have? How could that save you the sort?
10. Show `mark-minutes`, then step through it. Where did the order come from?
11. What should happen when a flag is already set? Show `flag-taken`.

## Traps

- **Forgetting midnight.** Ask: "What is the gap between ten to midnight and ten past?" Let them run `across-midnight`.
- **Dropping repeats.** Ask what the answer is when two entries are the same time. Let them run `repeated-time`.
- **Comparing neighbours in the order given.** Next to each other in the list is not next to each other on the clock. Let them run `example-4`.
- **Adding 1439 for the day.** The last minute is number 1439, but the day has 1440 of them. Let them run `value-limits-pair`.

## Prerequisites

- Turning a clock time into a number of minutes.
- Sorting a list of numbers.
- A list used as flags, looked up by position.
