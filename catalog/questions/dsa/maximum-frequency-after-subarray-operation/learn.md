## Pattern

Kadane's algorithm on scores, run once for each value: +1 for the value we aim at, -1 for `k`, and 0 for the rest.

## Key insight

One shift turns only one value into `k`, and it spoils every `k` in its block. So fix that value, score each position by what the shift does to it, and find the block with the largest sum.

## Questions that lead there

1. Show `question`. After one shift, can two different values both become `k`?
2. Show `one-shift` one stage at a time. What does the shift win, and what does it lose?
3. How would you find the best block with no cleverness at all? Show `every-block`, then step through it.
4. How many blocks is that for 100,000 positions? What gets counted again in each row?
5. Suppose we only aim at the 1s. What is each position worth to a block: a 1, a `k`, anything else?
6. Show `scan`, and step to box 0. Why should no block start there?
7. Step to box 3. It costs one. Why keep the block open?
8. Finish `scan`. Why is the answer not just the best gain?
9. Which value should we aim at? Show `every-value`, then step through it.
10. Why does the value `k` itself get no scan?

## Traps

A target here is a copy of the value k.

- **Counting a value everywhere.** Ask what happens to a target between two copies of the value. Let them run `block-with-target-inside`.
- **Dropping the block at every target.** Ask whether losing one can be worth it. Let them run `example-4`.
- **Letting the gain fall below 0.** Ask: "Would a new block starting here do better?" Let them run `edge-values`.
- **Returning the last gain.** The gain can fall after its peak, so the best must be kept apart. Let them run `example-3`.
- **Forgetting the targets outside the block.** The gain is only the change. Let them run `example-2`.
- **Scanning for the target itself.** That counts its copies twice. Let them run `all-target`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running value and a best value at once.
