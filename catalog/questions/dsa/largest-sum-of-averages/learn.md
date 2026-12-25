## Pattern

Dynamic programming over the start of the list: decide only the last group, and reuse the best score of everything before it.

## Key insight

The last group starts somewhere. What comes before it is a shorter list cut into one group fewer, and only its best score matters. Work that score out once, keep it, and try every start for the last group.

## Questions that lead there

1. Show `question`. What would the score be with one group? What if we cut just before the last number?
2. Take one group and split it in two. Can both sides average less than the whole did? Show `split`, then step through it.
3. So is it ever worth using fewer than k groups?
4. Look at any finished cut. What does its last group look like, and where could it start?
5. Suppose you fix where the last group starts. What do you need to know about the numbers before it?
6. Does it matter how those numbers were cut, or only what they scored?
7. Show `last-group`, then step through it. Before each step, ask which upper box it will read and what the last group averages.
8. At the last step, why does the 8 do better with the 1 than alone?
9. How can you get the average of any run without adding it up again?

## Traps

- **Giving the largest values their own groups.** Ask whether the numbers left over are still neighbours. Let them run `peak-in-middle`.
- **Cutting into equal lengths.** Ask whether the 9 and the 40 should share a group with anything. Let them run `uneven-cut`.
- **Reading the row being filled.** One row, updated from left to right, lets a round use more groups than it has. Let them run `example-1`.
- **Dividing whole numbers.** The fraction is lost before it is added. Let them run `example-4`.

## Prerequisites

- Prefix sums, and how to get a run's sum from them.
- Filling rows of saved answers in an order where each one is ready before it is read.
- Decimal division, and comparing answers within a small error.
