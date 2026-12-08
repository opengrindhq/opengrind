## Search outward one mutation at a time

Think of each gene as a point. Two genes are joined when they differ in exactly one letter. The bank is the only set of points you may stand on, so the question is the shortest path from the start gene to the end gene through bank genes.

Start a queue with the start gene. At each step, take the next gene off the queue and try all one-letter changes to it. Ignore a change if it is not in the bank or has been seen already. If a change is the end gene, the answer is one more than the current step count. Otherwise mark it seen and add it to the queue.

Because the queue works level by level, the first time the end gene appears is at the fewest mutations. If the queue runs empty first, no path exists and the answer is `-1`.

Each gene has eight positions and three other letters at each one, so there are 24 changes to try per gene. With at most ten bank genes, the search is tiny. Time is O(b × L × 4 × L), where `b` is the bank size and `L` is 8. Space is O(b × L) for the seen set and the queue.

On the second example, `start_gene = "AAAAAAAA"`, `end_gene = "AAAAAACC"`, with bank `["AAAAAAAC", "AAAAAACC"]`:

| Step | Gene taken off the queue | Changes in the bank | Seen so far |
|---|---|---|---|
| 0 | AAAAAAAA | AAAAAAAC | AAAAAAAA, AAAAAAAC |
| 1 | AAAAAAAC | AAAAAACC, which is the end gene | answer is 1 + 1 = 2 |

The answer is 2.

If the start and end genes are equal, the answer is 0 before the search begins.
