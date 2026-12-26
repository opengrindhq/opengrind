## Pattern

Sort a copy, then walk over it once. The middle gives the median, and each run of equal values gives a count.

## Key insight

The median already needs a sorted copy. In that copy equal values stand side by side, so one walk counts every value. Smaller values come first, so on a tie the best so far is already the right one.

## Questions that lead there

1. Show `question`. What do you need to know about the list for each of the three answers?
2. The sum is 30 and there are 6 values. Is 30/6 in lowest terms? Show `reduce`, then go through its stages.
3. Why is one division enough when you use the largest number that goes into both?
4. Where is the middle of a list that is not in order? Show `middle`, then step through it.
5. What changes when the number of values is odd?
6. How would you find the mode with no cleverness at all? Show `every-pass`, then step through it.
7. What do we read again and again there? How many reads is that for 100,000 values?
8. Look at the sorted copy again. Where are the copies of one value? Show `runs`, then step through it.
9. Two runs have the same length. Why is it right to leave the best alone?
10. What if we picked the tied value that comes first in the given list? Show `first-seen`, then step through it.

## Traps

- **Leaving a fraction as it comes.** Ask whether 6/2 is in lowest terms. Let them run `reduce-trap`.
- **Taking one middle value for an even count.** Ask what lies halfway between 1 and 2. Let them run `even-median-trap`.
- **Giving a tie to the first value in the given list.** Ask which tied value the statement wants. Let them run `first-seen-trap`.
- **Giving a tie to the later run.** This happens when the best changes on an equal length too. Let them run `tie-modes`.

## Prerequisites

- Sorting a list and reading a value by its place.
- A single walk over a list, keeping the best so far.
- Writing a fraction in lowest terms, and the greatest common divisor.
