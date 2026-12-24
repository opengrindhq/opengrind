## Pattern

Binary search on the answer: guess a value, and check each guess with a quick count. The count is a sliding window over the sorted values.

## Key insight

A bigger guess can only add pairs, so one count rules out every guess on one side. The smallest guess with at least k pairs is the answer. Once the values are sorted, one pass counts the pairs for a guess, because the left end only moves forward.

## Questions that lead there

1. Show `question`. How many pairs do four values make, and what does each cell hold?
2. How would you find gap number k with no cleverness at all? Show `list-every-gap`, then step through it.
3. How many gaps is that for 10,000 values? How many of them did we want?
4. Suppose I claim the answer is at most 5. What would you count to check me?
5. If enough pairs fit under 5, which guesses can you forget? What if too few fit?
6. Which guess should you try next? Show `halve-the-range`, then step through it.
7. The first guess there is not the gap of any pair. Why does the search still end on a real gap?
8. What is the slow part now? Would sorting the values change any gap?
9. In sorted order, fix the right end of a pair. Where are all the partners that are close enough?
10. When the right end moves on, can a value that was too far away come back? Show `count-with-window`, then step through it.
11. How many moves do the two ends make in one count, and how many guesses are there?

## Traps

- **Searching from 1.** Ask what gap two equal values have. Let them run `trap-equal-pair`, where it returns 1 instead of 0.
- **Only checking neighbours after sorting.** Ask whether two values that aren't neighbours can still be close. Let them run `trap-adjacent`.
- **Moving the left end when the gap equals the guess.** Ask whether a gap of exactly mid is "at most mid". Let them run `example-3`, where it returns 5 instead of 4.
- **Setting hi to one below mid when enough pairs fit.** Ask whether mid itself could be the answer. Let them run `trap-adjacent`, where it returns 1 instead of 2.
- **Counting the right end as its own partner.** Ask how many values sit before the right end in the window. Let them run `example-3`, where it returns 0 instead of 4.

## Prerequisites

- Binary search over a range of numbers.
- Two ends moving forward along a sorted list.
