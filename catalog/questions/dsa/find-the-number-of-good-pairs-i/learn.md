## Pattern

Checking every pair from two lists. The lists are short, so the direct way is enough.

## Key insight

Whether a pair is good depends on that pair alone. Multiply the `nums2` number by `k`, divide the `nums1` number by the result, and see whether the remainder is 0.

## Questions that lead there

1. Show `question`. Pick one number from each list. What do you work out first, before you divide?
2. Take 8 and 2, with `k` equal to 2. What is the divisor? What does 8 leave when you divide by it?
3. Now take 8 and 3. Is that pair good?
4. Does the answer for one pair tell you about any other pair here, or can each be checked by itself?
5. How many pairs do these two lists make? Show `every-pair`, then step through it. Before each step, ask for the divisor and the remainder.
6. How do you make sure every pair gets its turn exactly once?
7. With 50 numbers in each list, how many checks is that? Is it worth looking for something faster?

## Traps

- **Leaving out `k`.** Ask: "What exactly are you dividing by?" Let them run `k-changes-the-divisor`, where the answer is 0.
- **Dividing the wrong way round.** Ask which number is being divided. Let them run `divisor-bigger-than-number`, where the answer is 0.
- **Dropping repeated values.** Each position makes its own pairs. Let them run `repeated-divisor`, where the three equal numbers all count.

## Prerequisites

- A loop inside another loop.
- The remainder operator, `%`, and what a remainder of 0 means.
