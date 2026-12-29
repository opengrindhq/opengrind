## Pattern

A running total (prefix sum) with a hash set of the totals seen so far. A question about the sum of a block becomes a question about two equal totals.

## Key insight

When the running total comes back to a value it had before, the numbers taken in since then add up to 0. So the answer is true exactly when some total comes up twice, counting the 0 before the first number.

## Questions that lead there

1. Show `question`. Can you find a block here that adds up to 0?
2. How would you check with no cleverness at all? Show `every-block`, then step through it.
3. How many blocks is that for 100,000 numbers, when the answer is false? What does each new row add up again?
4. Keep one total from the front of the list instead. Which two totals give the sum of a block in the middle?
5. When is that difference exactly 0?
6. Draw the total as a line. Show `same-height`, and step until the line comes back to an old height. What do the numbers in between add up to?
7. At a step where the height is new, how do we know that no block ending there works?
8. We only return true or false. What do we need to remember about each earlier total?
9. What is the total before the first number, and who needs it? Show `no-start`, then step through it.

## Traps

- **Starting with an empty set.** Ask: "What is the total just before a block that starts at the front?" Let them run `whole-run-cancels`.
- **Checking only whether the total is 0.** That finds only blocks that start at the front. Ask: "Could the block start later?" Let them run `zero-in-middle`.
- **Comparing only with the total just before.** That finds only a single 0. Let them run `repeat-running-total`.
- **Storing the total before looking.** Every total then finds itself. Let them run `single-positive`.

## Prerequisites

- Running totals, also called prefix sums, over a list.
- A hash set, for checking in constant time on average whether a value was seen.
