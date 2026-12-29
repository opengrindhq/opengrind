## Pattern

Binary search on the answer: guess a value, and check each guess with a quick count. The count is a sliding window over the array.

## Key insight

The subarrays with at most k different values fill the front of the sorted list. So counting them says whether the middle place holds k or less, without building the list. A window counts them in one pass, because its left end only moves forward.

## Questions that lead there

1. Show `question`. Pick a cell. Which subarray is it, and why does it hold that number?
2. How would you find the median with no cleverness at all? Show `list-every-count`, then step through it.
3. How many counts is that for 100,000 numbers? How many of them did we want?
4. Suppose I claim the median is at most 2. What would you count to check me?
5. Say 10 of the 15 subarrays hold at most 2 different values. Which places of the sorted list do they fill?
6. If the count reaches the middle place, which guesses can you forget? What if it falls short?
7. Which guess should you try first? Show `guess-by-count`, then step through it.
8. What is the slow part now? Fix the end of a subarray and move its start right. What can happen to its count?
9. So for one end, where are all the starts that fit? How many are there?
10. When the end moves on, can a start that had too many different values fit again?
11. Show `count-with-window`, then step through it. When the 2 joins, why does left pass two numbers and not one?
12. How many moves do the two ends make in one count, and how many guesses are there?

## Traps

- **Taking the larger of two middle entries.** Ask which place is the middle when there are ten counts. Let them run `example-1`, where it returns 2 instead of 1.
- **Counting subarrays with exactly mid different values.** Ask whether that number must grow with the guess. Let them run `example-2`, where it returns 3 instead of 2.
- **Setting high to one below mid when the count reaches the place.** Ask whether mid itself could be the answer. Let them run `example-2`, where it returns 1 instead of 2.
- **Using a place counted from 0 as if it were counted from 1.** Ask how many entries must be reached to cover the middle one. Let them run `ascending-run`, where it returns 3 instead of 4.
- **Adding one for each end instead of the window's width.** Ask how many starts share this end. Let them run `example-2`, where it returns 3 instead of 2.

## Prerequisites

- Binary search over a range of numbers.
- Two ends moving forward along an array, with a count of each value between them.
