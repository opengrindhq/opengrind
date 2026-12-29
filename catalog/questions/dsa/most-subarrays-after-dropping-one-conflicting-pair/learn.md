## Pattern

One sweep over the ends, keeping the largest limit and the second largest, and crediting each pair with what it blocks alone.

## Key insight

Dropping a pair opens only the subarrays that no other pair blocks. For a fixed end, those are the starts between the second furthest limit and the furthest one, and they all belong to one pair.

## Questions that lead there

1. Show `question`. When is a subarray blocked by a pair?
2. How would you find the best removal with no cleverness at all? Show `every-removal`, then step through it.
3. How much of the grid changes from one removal to the next? What does that repeated work cost for 200,000 pairs?
4. Fix where the subarray ends. Which starts does one complete pair block? Show the first stage of `one-end`.
5. Several pairs are complete. Which one decides how many starts are open?
6. Now show the counts in `one-end`. Which starts would open if one pair went, and which pair must it be?
7. Which two numbers tell you that for any end?
8. Move the end one place on. What can a newly complete pair change? Show `sweep`, then step through it.
9. In `sweep`, what happens at the last end, where two pairs reach equally far?
10. How do the open count and the gains give the answer?

## Traps

- **Dropping the pair that reaches furthest.** Ask: "On how many ends does it block, and who else blocks there?" Let them run `largest-left-end-trap`.
- **Crediting the whole blocked run.** Adding all the starts the furthest pair blocks forgets that another pair still blocks some of them. Let them run `chain-of-four`.
- **Ignoring a tie.** A pair that reaches exactly as far as the furthest one must become the second limit. Let them run `two-numbers-twice`.
- **Losing the old limit.** When a pair reaches further, the old furthest limit becomes the second one. Let them run `ends-only`.
- **Trusting the order inside a pair.** The larger number may come first. Let them run `reversed-list`.

## Prerequisites

- Counting subarrays by where they end.
- Keeping the largest and the second largest value in one pass.
- Grouping items by a number, with a list for each.
