## Pattern

Sort, then ask how many values must stand on each side of the answer.

## Key insight

In a sorted group of k, the median has a fixed number of chosen values before it and after it. A value too close to either end of the sorted list can't have that many. The first and last values left are the two answers.

## Questions that lead there

1. Show `question`. Choose any four of these numbers. What is their median?
2. With four numbers, two are in the middle. Which one counts?
3. How would you find both answers with no cleverness at all? Show `each-group`, then step through it.
4. How many groups is that for 15 numbers out of 30?
5. Which values never came up as a median? Why might that be?
6. Does a number's place in the original list change any median?
7. Show `enough-sides`. In a sorted group of four, how many chosen values come before the median, and how many after?
8. So can the smallest value of all be a median here? What about the next one? Step to check.
9. Now step on to the larger values. Which ones have too few after them?
10. Which group gives each answer?
11. The values that pass stand together. Which two places can we read without checking at all?

## Traps

- **Taking the upper middle value for even k.** Ask which of the two middle values the question wants. Let them run `even-upper-trap`.
- **Looking only at neighbours in the original list.** Ask whether a subsequence may skip a number. Let them run `extreme-values`.
- **Reading places without sorting first.** Ask what stands before the median, and in which order. Let them run `negatives`.
- **Starting the last k values one place late.** Ask where the last k of n values begin. Let them run `whole-row`.
- **Returning the smallest median first.** Ask which answer the question lists first. Let them run `rising`.

## Prerequisites

- Sorting a list, and what it costs.
- Counting places in a list from 0.
