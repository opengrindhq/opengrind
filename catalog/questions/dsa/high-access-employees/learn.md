## Pattern

Group by a key, sort each group, then move a window of fixed size along it. Here the window is three accesses wide.

## Key insight

In one employee's sorted times, take any access as the earliest of three. The two right after it are the closest it can have. So three accesses fit in one hour exactly when some three neighbours are less than 60 minutes apart.

## Questions that lead there

1. Show `question`. Who used the system three times inside one hour? How did you check?
2. If three accesses fit in one hour, at which of them could that hour start?
3. Suppose you try the hour at every access, and read the whole log each time. Which entries are you reading for nothing?
4. How would you keep one employee's accesses apart from the others'?
5. What single number could stand for 09:05, so that subtracting gives the real gap?
6. Show `by-name`, then step through it. Why is ivy's list out of order until the last step?
7. In ivy's sorted list, if 420 is the earliest of three, which other two give the smallest span?
8. Show `neighbours`, then step through it. Why can 420 be crossed out for good?
9. Why does ben, with two accesses 15 minutes apart, need no check at all?
10. Show `exact-hour`, then step through it. Is the 60th minute part of the hour?

## Traps

- **Counting exactly 60 minutes.** Ask whether 14:00 and 15:00 can share a period. Let them run `example-2`.
- **Counting by the clock's hour.** Show the picture of the wrong idea and ask whether an hour has to start on the hour. Let them run `clock-hour-straddle`.
- **Subtracting the digits as written.** Ask what 0915 minus 0855 gives, and how many minutes really passed. Let them run `clock-hour-straddle`.
- **Forgetting to sort.** Ask what third minus first gives when the third entry is the earlier one. Let them run `across-midnight`.
- **Comparing with the next access only.** Ask how many accesses that gap covers. Let them run `two-close-accesses`.
- **Checking only the first three.** Ask what happens when an early access stands alone. Let them run `spread-across-the-day`.
- **Adding a name twice.** Ask what happens when two groups of three both fit. Let them run `unsorted-log`.
- **Wrapping around midnight.** Ask whether 23:55 and 00:05 on the same day are close. Let them run `across-midnight`.

## Prerequisites

- Splitting a time written as text and turning the parts into numbers.
- Grouping items by name in a hash map, which finds a list by its name.
- Sorting a list, and reading an item two places ahead without running past the end.
