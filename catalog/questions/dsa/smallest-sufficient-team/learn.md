## Pattern

Build up a covered set one person at a time, and keep only the best team for each set that can be reached.

## Key insight

With few required skills, a set of skills fits in a number with one bit per skill. Two teams that cover the same set of skills are equally good for everything after, so only the smaller one is worth keeping.

## Questions that lead there

1. Pick two people. What do they cover together, and what is still missing?
2. If two different teams end up knowing exactly the same skills, does it matter which one you have?
3. How many different sets of covered skills can there be, given at most 16 skills?
4. When a new person joins, which of the sets you already have can they add to?
5. What would it cost to try every group of people, and how does that compare with trying every set of skills?

## Traps

- **Taking the person with the most new skills.** Ask: "Does the person who adds the most now always belong to the smallest team?" Let them run `most-new-trap`.
- **Keeping everyone who adds something.** Ask: "Once a later person arrives, could an earlier one be dropped?" Let them run `keep-every-new-trap`.

## Prerequisites

- Subsets and bits: a set of up to 16 items as a number.
- Dynamic programming over states, where each state keeps its best value.
