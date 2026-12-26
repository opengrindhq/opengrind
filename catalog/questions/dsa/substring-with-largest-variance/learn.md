## Pattern

Kadane's scan, once for each ordered choice of two letters: one counts up, the other down, and a front below zero is dropped.

## Key insight

For two fixed letters, one counts +1 and the other -1, so a run's total is its gap. A front below zero only pulls a run down, so drop it. A gap needs both letters, so keep a second total for runs that contain the letter that counts down.

## Questions that lead there

1. Show `question`. How do you work out the variance of one substring?
2. How would you find the largest with no cleverness? Show `every-piece`, then step through it.
3. About how many substrings do 10,000 letters have?
4. Suppose you knew the common letter and the rare one. What could each letter score, so that a total is the gap?
5. The letters in front total below zero. Would you keep them for the next letter?
6. In `bbaaa`, what does the run `aaa` total? Is that a gap between two letters?
7. So what second total do you need, and what happens to it at each letter? Show `walk`, then step through the first scan.
8. Why does the second total keep letters in front that the first one drops?
9. Nobody tells you the two letters. What do you do? Step through the second scan of `walk`, then show `pairs`.
10. How many scans is that at most, and what do they cost?

## Traps

- **A run of one letter.** Ask: "What does a run of one letter say about the gap between two?" Let them run `run-without-partner`.
- **A flag that never resets.** Ask: "After the run starts fresh, which letters are still inside it?" Let them run `stale-b-flag`.
- **Only one total.** Dropping the front also drops the rare letter in it. Ask which run gives the answer, and let them run `example-4`.
- **Counting absent letters as zero.** Ask what the rarest letter is when only one letter appears. Let them run `example-2`.

## Prerequisites

- Counting letters with an array or a map.
- The best total of a run that ends at each position, as in Maximum Subarray.
