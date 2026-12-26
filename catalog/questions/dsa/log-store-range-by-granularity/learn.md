## Pattern

A small class that stores records and filters them by a range. The work is in deciding what the range compares.

## Key insight

Every field has a fixed width and leading zeros, so text order is time order. Ignoring the smaller fields means dropping the end of the text. Cut start, end and every log at the same column, and two text comparisons decide whether a log is inside.

## Questions that lead there

1. Show `question`. Log 1 is at 08:30 and start says 12:00 on the same day. Should the Day question return it?
2. So which fields does Day ignore, and in which of the times?
3. How would you compare two dates by hand? Which field do you look at first, and when do you stop?
4. Show `fields`, then step through it. Log 3 has a smaller month than start. Why is it still inside?
5. Every read splits a timestamp and makes numbers of it. Do we need the numbers? Show `order` at its first stage, and ask which log is earlier just by reading from the left.
6. Show the second stage of `order`. Which field holds the first difference? Why does that settle the time order too?
7. Show the last stage. What went wrong when the zero was left out?
8. If text order is time order, what is left of a timestamp when the smaller fields are ignored?
9. How many characters does Month keep? Did you count the colon?
10. Show `cut`, then step through it. The first two steps have the same start and end. Why do the answers differ?
11. What happens if you cut end but forget start? Show `missed`, one stage at a time.
12. In what order do your ids come out, and what order does the answer need?

## Traps

- **Ignoring the granularity.** Ask what should happen to a log late in end's month. Let them run `month-across-new-year`.
- **Cutting end but not start.** Ask whether the month written in start matters at Year granularity. Let them run `year-spans-months`.
- **Checking each field on its own.** Ask whether January 2012 is after December 2011, and which field says so. Let them run `month-across-new-year`.
- **Forgetting the colons.** Ask them to count the characters of a year and a month. Keeping 6 for Month mixes October to December. Let them run `month-across-new-year`.
- **A strict end.** Ask whether the range includes its end. Let them run `hour-end-inclusive`.
- **Ids in the order they were put.** Ask what order the answer needs. Let them run `ids-out-of-order`.

## Prerequisites

- How two texts compare, character by character.
- Taking the first few characters of a text.
- Sorting a list of integers.
