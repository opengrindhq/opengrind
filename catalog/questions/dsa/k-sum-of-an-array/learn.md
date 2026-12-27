## Pattern

Best-first search: a min-heap gives the smallest choice so far, and each choice taken leads to the next ones.

## Key insight

Every sum is the largest sum minus a set of costs. So the kth largest sum is the kth smallest drop taken away from the largest sum, and each drop is reached from exactly one drop that is no larger.

## Questions that lead there

1. Show `question`. How many subsequences do three numbers make? How many would 100,000 make?
2. Which subsequence has the largest sum? How do you know without trying the others?
3. Show `costs`, then step through it. What happens to the largest sum if you leave out the 4? If you put in the -2?
4. So how can you write any other sum, using 12 and these costs? Try it for the subsequence that keeps all four numbers.
5. If we want the sums from largest to smallest, in what order do we want the drops?
6. Show `walk` at its start. What is the smallest drop of all? Which one comes right after it?
7. Before the second step, ask: "Once 2 is taken, which drops could come next?" Then step.
8. Can following a line ever make a drop smaller? What does that say about the blank circles?
9. Before the last step, ask: "Which blue circle is next?" Step, and read the answer from the row of sums.
10. Pick a blank circle. How many ways lead into it? Why does that matter when equal sums count separately?

## Traps

- **Taking away only one cost.** Ask: "Could two small costs together come before one large one?" Let them run `greedy-trap`.
- **Adding but never swapping.** Ask which move gives a drop without the smallest cost. Let them run `example-1`.
- **Forgetting the empty drop.** Ask what the first sum in the list is, and what it takes away. Let them run `example-2`.
- **Merging equal sums.** Ask whether two different sets with the same total are one subsequence or two. Let them run `example-3`.
- **Adding up every number for the largest sum.** Ask what a negative number does to the total. Let them run `one-negative`.
- **Sums kept in 32 bits.** Ask how large the sum of 100,000 numbers near a billion gets. Let them run `large-mixed`.

## Prerequisites

- Sorting, and absolute values.
- Min-heaps: put a value in, take the smallest out.
- What a subsequence is, and why `n` numbers make 2ⁿ of them.
