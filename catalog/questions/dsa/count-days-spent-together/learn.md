## Pattern

Where two ranges meet: from the larger start to the smaller end. Turn each date into one number first, so the ends can be compared and subtracted.

## Key insight

The first shared day is the later arrival, and the last is the earlier departure. Every day between them is in both stays, so one subtraction plus one counts them.

## Questions that lead there

1. Show `question`. Point at the days both people are there. How did you find them?
2. How many days lie between February 20 and March 5? What makes that harder than 5 to 20?
3. How would you turn a date into one number? Show `day-numbers`, then step through it.
4. With only numbers, what is the simplest way to count the shared days? Show `walk`, then step through it.
5. Look at the green days. Which two of them would be enough to know the rest?
6. Who decides the first shared day, the person who arrives first or the one who arrives second? And the last one? Step through `two-ends` up to its second step.
7. The ends are 64 and 68. How many days is that? Take the last step of `two-ends`.
8. What does your sum give when Alice leaves ten days before Bob arrives? Step through `apart`.

## Traps

- **Forgetting to add one.** Ask: "Both are there on July 4 only. What does your subtraction give?" Let them run `same-day-only`.
- **Returning a negative count.** Ask: "What if Alice has left days before Bob arrives?" Let them run `apart-by-days`, then show the picture apart. The third example doesn't catch this, because its sum is exactly 0.
- **Treating every month as 30 days.** Ask: "How many days is it from February 28 to March 1?" Let them run `leap-free-february`.
- **Assuming Alice arrives first.** Ask: "What if Bob is there already when Alice comes?" Let them run `mirror-stays`.

## Prerequisites

- Cutting a string into parts and reading them as numbers.
- Adding up the first few values of a list.
- The larger and the smaller of two numbers.
