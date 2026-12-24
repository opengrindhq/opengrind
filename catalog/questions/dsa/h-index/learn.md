## Pattern

Count how many items have each value, then add up the counts from the top. Values too large to matter share the last bucket.

## Key insight

With `n` papers, `h` can't be more than `n`. So a paper with more than `n` citations can count as having `n`, and `n + 1` buckets are enough. Walking `h` down by one adds only the papers in bucket `h`.

## Questions that lead there

1. Show `question`. If someone claims that h is 5 here, how would you check it?
2. What is the largest h that six papers could ever give? Why?
3. Which h would you try first, and when can you stop? Show `try-each`, then step through it.
4. What does each try read again? For 5,000 papers, how many reads could that be?
5. Put the papers in order, most cited first. What does a paper's position tell you? Show `ranked-scan`, then step through it.
6. Once one position fails, why can no later one work?
7. Do we need the full order? For one h, what is the only thing we count?
8. A paper has 9 citations and there are only 6 papers. Would anything change if it had 6? Show `fill`, then step through it.
9. When h goes down by one, which papers join the ones that already passed? Show `walk-down`, then step through it.
10. How many buckets are there, and what does that make the total cost?

## Traps

- **Trying only counts that a paper has.** Ask whether h must be a number in the list. Let them run `gap-value`.
- **Making the top bucket one too small.** Ask what the largest possible h is when every paper is cited a lot. Let them run `triple-seven`.
- **Counting papers with more than h citations.** Ask what "at least" allows. Let them run `example-3`.
- **Walking up and stopping at the first h that passes.** Ask whether h = 0 ever fails. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- Sorting a list from largest to smallest.
- Keeping a running total.
