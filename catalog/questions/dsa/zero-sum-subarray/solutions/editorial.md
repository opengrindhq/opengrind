## Check every block

Some block of neighbouring numbers may add up to 0, but we don't know where it starts or where it ends.

The simplest way is to try them all. Pick a start, then take in one number at a time and keep the sum. If the sum is ever 0, the answer is true.

The picture below runs this on the first example, `nums = [4, -1, 3, -2, 1, 5]`. The grid beside the list has a cell for every block: the row is where it starts, the column where it ends. Each step fills one cell.

<figure data-figure="every-block"></figure>

It is correct, because no block is skipped before a 0 turns up. But when the answer is false, every cell must be filled. For 100,000 numbers that is about 5 billion sums. This is O(n²) time and O(1) space. We need one step to settle many blocks at once.

## Running totals in a set

Each row of that grid adds up the same numbers again. Keep one sum instead: the running total of everything from the front of the list.

Draw that total as a line. A positive number moves it up, a negative one moves it down. Now suppose the line comes back to a height it had before. The numbers taken in since then moved it, but left it where it was. So **they add up to 0**.

That turns the question into a simpler one: does any running total come up twice? A set of the totals seen so far answers it with one look per number.

1. Start the total at 0, and put that 0 in the set.
2. Add the next number to the total.
3. If the total is already in the set, return true.
4. If not, put it in the set and move on. If the list ends, return false.

The picture below runs this on the same list. Watch the line: the answer appears the moment it returns to 4.

<figure data-figure="same-height"></figure>

A running total from the front is called a prefix sum. A set that finds a value in one look is a hash set.

### Why nothing is missed

Take any block. Its sum is the total at its end minus the total just before its start. That difference is 0 only when the two totals are equal. When we reach the end of the block, the earlier total is already in the set. So one look settles every block that ends there.

### The 0 at the start

A block that starts at the front has no number before it. The total just before it is 0, so that 0 must be in the set from the beginning.

The picture below runs the version that forgets it, on `nums = [4, 2, -6]`. All three numbers add up to 0, but it returns false.

<figure data-figure="no-start"></figure>

The order matters too: look first, then store. If the new total went into the set before the look, it would always find itself. Then even `nums = [7]` would return true.

### Cost

Each number costs one addition, one look and at most one store. A look takes constant time on average, so this is O(n) time. The set can hold a total for every number, so it is O(n) space.
