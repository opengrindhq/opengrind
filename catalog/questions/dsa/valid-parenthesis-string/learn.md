## Pattern

A greedy pass that keeps the range of counts still possible, from fewest to most, instead of trying each choice.

## Key insight

A star moves the count of open brackets down one, up one, or not at all. So the counts that some reading can reach form a block with no gap, and its two ends, `low` and `high`, say all there is to know. A count below zero is a reading that has failed, so `low` never goes below zero. If `high` does, every reading has failed. At the end, the answer is true when `low` is zero.

## Questions that lead there

1. Show `question`. How would you check the string if it had no stars?
2. A star has three readings. How would you find the answer with no cleverness? Show `every-reading`, then step through it.
3. How many readings does a string with 40 stars have?
4. In the last step of `every-reading`, look at the star's row. Which counts are marked, and is there a gap?
5. Two readings reach the same count at the same character. Does it matter which one we follow from there?
6. If the possible counts are a block, how many numbers do you need to remember it? Show `range`, then step through it.
7. What does a count of -1 mean, and why can we throw it away?
8. When can you stop early with a no? Show `too-many-closes`.
9. No step fails, but the answer is still no. What does the last row look like? Show `still-open`.

## Traps

- **Counting only.** Ask whether the order of the brackets matters. Let them run `counts-only-trap`.
- **Every star as an open bracket.** Ask what else a star can be when nothing needs opening. Let them run `star-open-trap`.
- **Letting low go below zero.** Ask what a later `(` would do to a count of -1. Let them run `example-4`.
- **Checking only high.** Ask what is left open at the end. Let them run `open-run`.

## Prerequisites

- Checking a string of one kind of bracket with a single count.
- Saying why a set of choices can be replaced by what they lead to.
