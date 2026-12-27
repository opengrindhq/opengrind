## Pattern

Group by a key, sort each group, then move a window of fixed size along it. Here the window is three neighbours.

## Key insight

Only one worker's own uses count together. In that worker's sorted minutes, take any use as the earliest of three. Its next two neighbours give the smallest span it can have. So three uses fit in an hour exactly when some three neighbours do.

## Questions that lead there

1. Show `question`. Which worker used the card three times within one hour? How did you find those uses?
2. If three uses fit in one hour, at which of them could that hour start?
3. Show `each-hour`, then step through it. Why does the hour that starts at 08:10 count only one use?
4. How many comparisons is that for 100,000 entries? Which of them could never matter?
5. How would you keep one worker's uses apart from the others'?
6. What single number could stand for 09:50, so that subtracting gives real minutes?
7. Show `by-worker`, then step through it. Why does 465 have to move before we measure?
8. Now a worker has five uses. If the first one is the earliest of the three, which other two give the smallest span?
9. Show `neighbours`, then step through it. Why can 10 be crossed out for good?
10. Show `check`, then step through it. By how much does eve miss the alert?

## Traps

- **Reading the time as one number.** Show the picture of the wrong idea and ask what a new hour adds to the number. Let them run `trap-minutes-not-digits`.
- **Leaving out the exact hour.** Ask whether 09:00 and 10:00 fit in one hour together. Let them run `trap-exactly-one-hour`.
- **Forgetting to sort.** Ask what third minus first gives for eve in the order given. Let them run `example-2`.
- **Measuring to the second use.** Ask how many uses that span covers. Let them run `just-over-one-hour`.
- **Checking only the first three.** Ask what happens when an early use stands alone. Let them run `single-name-whole-day`.
- **Counting uses by the clock's hour.** Ask whether 09:50 and 10:10 are within one hour of each other. Let them run `trap-minutes-not-digits`.
- **Returning names in the order found.** Ask who is found first and who is listed first. Let them run `example-3`.

## Prerequisites

- Splitting a time written as text and turning the parts into numbers.
- Grouping items by name in a hash map, which finds a list by its name.
- Sorting a list, and reading an item two places ahead without running past the end.
