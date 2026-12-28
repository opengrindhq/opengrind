## Pattern

Running totals (prefix sums), a sorted list of the starts worth keeping, and one binary search for each end.

## Key insight

A run's sum is the total at its end minus the total at its start. Only a start whose total is higher than every total before it can give the longest run. Those totals are already sorted, so one search finds the earliest start that is high enough.

## Questions that lead there

1. Show `question`. Which runs are allowed, and what do we return?
2. How would you find the answer with no cleverness? Show `every-start`, then step through it.
3. How many runs is that for 100,000 numbers?
4. Why can't we stop adding when the sum goes over k?
5. Could one window that drops numbers from the left do it? Show `window`, then step through it. Which numbers did it drop too early?
6. How can you get a run's sum from two running totals? Show `running-totals`, then step to the end.
7. For a fixed end, does a higher total at the start make the sum bigger or smaller?
8. Start 1 has total 5 and start 2 has total 2. Could the longest run ever begin at start 2?
9. So which starts are worth keeping? Show `useful-starts`, then step through it. What do you notice about their totals?
10. The total is now 8 and k is 2. How high must the start's total be?
11. Several kept starts may be high enough. Which one do we want, and how do we find it quickly? Show `search`, then step through it.

## Traps

- **Dropping numbers from the left while the sum is over k.** Ask what a negative number further on would do to the sum. Let them run `negative-later-trap`.
- **Looking for a start total strictly higher than the total minus k.** Ask whether a sum of exactly k is allowed. Let them run `single-fits`.
- **Keeping every start.** The list is no longer sorted, so the search can miss the earliest good start. Let them run `negative-prefix`.
- **Leaving out the total of zero before the first number.** Ask how a run that begins at the first number gets its sum. Let them run `all-zero`.
- **Taking the latest start that is high enough.** Ask which start gives the longest run. Let them run `rising`.

## Prerequisites

- Running totals, and how the difference of two gives the sum of the numbers in between.
- Binary search for the first value in a sorted list that is at least a target.
