## Pattern

State-space encoding, where each agent contributes multiple distinguishable outcomes across time.

## Key insight

With T testing rounds, a single pig produces T + 1 outcomes: it dies in round 1, round 2, ..., round T, or survives all rounds. Therefore, p pigs distinguish (T + 1)^p buckets. The minimum number of pigs needed is the smallest integer p such that (T + 1)^p >= buckets.

## Questions that lead there

1. How many testing rounds can fit into the total allotted minutes?
2. If you only had 1 pig and T rounds, what are all the different things that could happen to that pig?
3. Notice that surviving all rounds is an informative outcome on its own. How many total outcomes is that for one pig?
4. When you have two pigs acting independently, how do their possible outcomes combine?
5. How does this power formula relate to the number of buckets you need to distinguish?

## Traps

- **Zero pigs for one bucket.** If there is only 1 bucket, no testing is needed at all, so zero pigs are required. Test: `counterexample-single-pig-bug`.
- **Assuming binary outcomes.** With multiple rounds, each pig has more than 2 outcomes across time. Test: `counterexample-binary-log`.
- **Off-by-one on powers.** If the bucket count exceeds a power of outcomes by even 1, an extra pig is needed. Test: `just-above-power`.
- **Partial rounds.** Testing time that does not divide evenly does not grant an extra full round. Test: `uneven-minutes`.

## Prerequisites

- Integer division and powers.
- Independent combinations (product rule).
