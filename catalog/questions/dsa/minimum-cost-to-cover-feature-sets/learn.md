## Pattern

Dynamic programming over a count and a mask, often called bitmask DP: one cheapest total for each number of models and each set of features.

## Key insight

Take two groups of the same size with the same features. Whatever joins later adds the same to both, so only the cheaper one matters. There are only four sets of features, so there are few totals to keep. Add models one at a time, from the largest group size down, so no model joins a group it is already in.

## Questions that lead there

1. Show `question`. What must a pick of k models have, and what makes one pick better than another?
2. Would you take the k cheapest models? Can you find three models where that fails?
3. How would you find each answer with no cleverness at all? Show `groups`, then step through it.
4. One more model doubles the number of groups. What does that mean for 500 models?
5. The two cheap models in `groups` have the same cost and the same feature. Did it matter which one the third model joined?
6. Now say one costs 2 and the other costs 4, both with only A. Could the group with the dearer one ever win? So what do we need to remember about a group, and what can we forget?
7. How many different sets of features are there? So how many totals do we keep for each group size?
8. Show `boxes` at its start. What does one box mean? Why does the empty group have a 0?
9. Step through `boxes`. Before each step, ask which box the total goes to, and whether it will replace what is there.
10. Model 2 has no features. Why do we still add it?
11. In which order should a model visit the rows? Let them guess, then step through `upward`. Whose total is in the box that the last step reads?
12. At the end, where are the answers, and what does a blank box there mean?

## Traps

- **Taking the k cheapest models.** Ask whether the two cheapest have both features between them. Let them run `cheapest-trap`.
- **Going up on the count.** Ask who wrote the total they just read. Step through the picture that goes up, then let them run `cheap-model-reused`.
- **Skipping models with no features.** They only add cost, but a pick needs exactly k models. Let them run `no-feature-model`.
- **Answering for at most k models.** A cheaper, smaller pick doesn't count. Ask what the answer for all four models must be. Let them run `example-1`.
- **Adding the masks instead of using OR.** Two models with only A give 1 + 1 = 2, which means only B, and one more model can push the sum past 3. Let them run `cheapest-trap`.

## Prerequisites

- Lists of lists, and a loop that counts down.
- Bitwise OR on small numbers: 1 | 2 is 3, and 1 | 1 is still 1.
