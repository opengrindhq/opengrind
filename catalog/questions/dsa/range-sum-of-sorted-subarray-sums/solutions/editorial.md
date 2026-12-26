## List every sum and sort

Two wanted sums can sit side by side in the sorted list and come from opposite ends of the array. So nothing in the array says which pieces fill positions `left` to `right`.

The direct way makes every sum. Fix where a piece starts, then extend it one element at a time. Each new sum is the last one plus one element. Sort the list and add up the wanted positions.

The picture below does this for `[2, 1, 3]`, with positions 2 to 4 wanted.

<figure data-figure="list-and-sort"></figure>

Positions count from 1, but the code's list starts at index 0. So position `left` is `sums[left - 1]`.

An array of `n` elements has n(n + 1)/2 pieces. For 1,000 elements that is 500,500 sums to store and sort, which is O(n² log n) time and O(n²) space.

## Find each value's positions without sorting

Look at the sorted list again. Equal sums stand side by side, and the sort's only job is to line them up. We can do that without a list.

No sum is larger than the sum of the whole array, which is at most 1,000 × 100 = 100,000. So keep one counter for each value up to that. Make the same pieces, but only count their sums.

<figure data-figure="tally"></figure>

**The counters say exactly which positions each value fills.** Suppose `seen` sums are smaller than `v`, and `c` sums equal `v`. Then `v` fills a block of positions, from `seen + 1` to `seen + c`.

Walk the values from smallest to largest. For each one, work out its block and keep the part between `left` and `right`. Add `v` once for every position in that part. The picture below draws the sorted list only to compare. Watch each block land on its own sums.

<figure data-figure="walk"></figure>

### Why it is correct

When the walk reaches `v`, every smaller value has been counted and no larger one has. So the block starts right after `seen`, just where the sort would put it. Each piece raised one counter by one, so the blocks cover every position once.

A block can also stick out of the wanted positions. The part that counts starts at the block's start or `left`, whichever is later. It ends at the block's end or `right`, whichever is earlier. If that start is past that end, the block adds nothing.

Skipping this cut is the usual slip. On `[1, 1, 1]` with positions 2 to 5 wanted, the value 1 fills positions 1 to 3. Only two of those are wanted. Adding all three gives 7, not 6.

<figure data-figure="whole-block"></figure>

Two more slips:

- **Dropping repeated sums.** Every piece has its own position. For `[1, 1]` with positions 1 to 2, the answer is 1 + 1 = 2. A set of sums gives 1 + 2 = 3.
- **Forgetting the modulo.** With 1,000 elements of 100 and every position wanted, the total is 16,716,700,000. Positions and counts are never reduced, only the total.

### Cost

Making the sums still takes O(n²) time, so that part is no faster. The walk takes one step per value, up to S, the sum of the array. That is O(n² + S) time, with no sort.

The counters take O(S) space: at most 100,001 of them, in place of 500,500 stored sums. This works because the elements are small. If they could reach a billion, there would be too many values to count.
