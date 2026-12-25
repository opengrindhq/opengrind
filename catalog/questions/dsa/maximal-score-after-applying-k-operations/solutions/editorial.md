## Read the whole list for each move

Every move should score as much as it can, so we want the largest number. The catch is that the number we take comes back smaller. It may still be larger than everything else, or it may not. So each move has to look again.

The direct way does exactly that. For each move, read the whole list and find the largest number. Add it to the score, then put a third of it, rounded up, in its place. In whole-number code, that third is `(x + 2) / 3`, with the division rounding down.

The picture below runs this on the fourth example, `nums = [16, 2, 28, 13, 19]` with `k = 6`. Watch move 5, where the 28 has come back as a 10 and wins again.

<figure data-figure="scan"></figure>

### Why taking the largest is right

A choice that looks best now can sometimes cost us later. To see that this one can't, write out every number a move could ever score. Each starting number gets a row: what it scores the first time, the second time, and so on.

<figure data-figure="all-scores"></figure>

No row ever rises. So the number a row offers now is at least as large as anything after it. The largest number on offer is therefore the largest one left in the whole grid. After `k` moves we hold the `k` largest numbers, and no other choice can add up to more. A method that takes the best choice now and never goes back on it is called greedy.

### Where it goes wrong

**Sorting only once.** Sorting the starting numbers and adding the first `k` sees only the first column of that grid. On `nums = [4, 1, 11]` with `k = 3`, it scores 11 + 4 + 1 = 16. The 11 comes back as a 4, so the answer is 11 + 4 + 4 = 19.

**Rounding down.** On `nums = [4]` with `k = 2`, a third of 4 rounds up to 2, so the score is 6. Rounding down gives 5.

### Cost

Each move reads all `n` numbers, so the time is O(k · n). At the limits that is 100,000 × 100,000, or 10 billion reads, which is too slow. The copy of the list takes O(n) space.

## Keep the largest in front

The scan reads the whole list again, though the last move changed only one number. All a move needs is the largest number now.

A **max-heap**, the usual way to build a priority queue, answers that without reading the rest. It keeps its largest number in front. Taking that number out, or putting a new one in, costs O(log n).

So load every number into a max-heap. Each move takes the front number, adds it to the score, and puts a third of it, rounded up, back in. The picture below runs the same example. The numbers it adds are the orange ones of the grid, in the same order.

<figure data-figure="heap-moves"></figure>

### Why it's correct

Before every move, the heap holds exactly what the list would hold, so its front is the number the scan would find. Two equal numbers can come out in either order. They score the same and leave the same number behind.

The score needs a 64-bit integer. With 100,000 numbers of a billion and 100,000 moves, it reaches 10¹⁴.

### Cost

Building the heap takes O(n) in Python and C++. Each move takes one number out and puts one in, for O(log n). The total is O(n + k log n) time. The heap takes O(n) space.

The Java and JavaScript versions here add the numbers one by one, which can take O(n log n) in place of O(n).
