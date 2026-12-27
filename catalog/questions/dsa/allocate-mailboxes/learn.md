## Pattern

Dynamic programming over blocks of a sorted list: work out what each block costs, then decide only the last block and reuse the least total for the houses before it.

## Key insight

Houses that share a mailbox are neighbours, and their mailbox does best on the middle house. So every block has one fixed total walk. All that is left is where to cut, and the last cut needs only the least total before it.

## Questions that lead there

1. Show `question`. If two houses use the same mailbox, what about a house standing between them?
2. So what do the houses of one mailbox look like once the list is sorted?
3. Take one block. Pair its two end houses. Does it matter where between them the mailbox stands? Show `middle-house`, then step through it.
4. Which spots are good for every pair at once? What if the number of houses is odd?
5. Would the average position do as well? Show `far-house`, then step through it. Ask which house's walk changes.
6. Show `block-walks`, then step through it. Before each step, ask where the mailbox stands and what the walks add up to.
7. Now only the cuts are open. Suppose you fix where the last block starts. What do you need to know about the houses before it?
8. Does it matter how those houses were cut, or only what they total?
9. Show `best-cut`, then step through it. Before each step, ask which orange box and which blue box it will add.
10. Why does the top row say 0 only for no houses?

## Traps

- **Putting the mailbox at the average position.** Ask who walks further when one house is far away. Let them run `far-outlier`: the average gives 131, and the answer is 99.
- **Forgetting to sort.** A block of the unsorted list can hold houses from both ends of the street. Let them run `example-2`: it gives 24, and the answer is 9.
- **Cutting at the widest gaps.** Ask what to do when all gaps are equal. Let them run `row-of-tens`: cutting off an end house gives 6, and the answer is 4.
- **Mailbox on the block's first house.** Ask whether moving it one house along helps more people than it hurts. Let them run `short-row`: it gives 6, and the answer is 4.

## Prerequisites

- Sorting a list, and reading a block of it by its first and last position.
- Distance on a line as an absolute difference.
- Filling a grid of saved answers in an order where each one is ready before it is read.
