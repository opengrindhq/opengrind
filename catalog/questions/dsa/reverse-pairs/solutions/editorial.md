## Check every pair

Any earlier number may form a pair with any later one. Nothing in the order of the list says which ones do.

The simplest way is to test them all. For each position `i`, look at every later position `j`. Count the pair when `nums[i]` is more than twice `nums[j]`.

The picture below walks the first example. The triangle has a cell for every pair, and each step settles one cell.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 50,000 numbers make about 1.25 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need one comparison to settle many pairs at once.

## Merge sort that counts crossing pairs

If the later numbers were sorted, one comparison would say a lot. When 9 is not more than twice 5, it is not more than twice anything bigger either. But sorting the whole list loses which number came first.

So sort only what is already settled. Take two blocks side by side, each sorted. Every number in the left block came before every number in the right one, whatever happened inside each. Count the pairs between the two blocks, then merge them into one sorted block.

Start with blocks of one number and double the size each round. The picture below shows the pairs each merge settles.

<figure data-figure="merges"></figure>

Two places share a block for the first time at exactly one merge. So every pair is counted at that merge, and never again. This is merge sort with a count added before each merge.

### Counting one square with one pointer

Now count the pairs between two sorted blocks. Go through the left numbers from smallest to largest. A pointer `j` moves past each right number that the left number is more than twice. All the numbers `j` has passed count.

The next left number is at least as big. So everything already passed still counts, and `j` never moves back.

Watch the last square in the picture below. Blue cells are counted with no new comparison, and the crossed-out cells after `j` are never looked at.

<figure data-figure="crossing"></figure>

### Why nothing is missed

`j` stops at the first right number that fails. The right block is sorted, so every number after it fails too. Everything before `j` passed for this left number or a smaller one, so it counts. The row is exact.

Three slips break this:

- **Comparing without the factor of two.** `[4, 2]` has no reverse pair, because 4 is exactly twice 2.
- **Doubling in 32 bits.** Twice 1,200,000,000 wraps round to a negative number. Then `[2000000000, 1200000000]` returns 1, but the answer is 0. Use a 64-bit type.
- **Counting inside the merge loop.** The merge asks which number is smaller. The count asks about twice the number. They need separate passes with separate pointers.

### Cost

The block size doubles each round, so there are about log₂ n rounds. In a round, the counting pointers and the merges each pass over the list once. That is O(n log n) time. The merged copy takes O(n) space.
