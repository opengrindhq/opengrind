## Close a block when the next number is not next

It is easy to see where a block starts. The hard part is knowing when it is over, and writing it out exactly once.

We could take each number and search the whole list for the one above it. That is right, but every search reads the list again: O(n²) time for a list of `n` numbers.

The list is sorted, so no search is needed. If 14 is in the list, it sits right after 13. If something else sits there, 14 is missing, and the block that ends at 13 can never grow again.

So one look at the next number decides everything:

- It is one more than this number: the block stays open.
- It is anything else, or the list has ended: write the block out. The next number, if there is one, starts a new block.

We only have to remember where the open block started. Its end is the number we are looking at.

The picture below walks the first example. Watch the grid under the list. Every red cell is a number that would have kept a block going but isn't there. That is where the block gets written.

<figure data-figure="walk"></figure>

When a block closes, its first and last number may be the same. Then it holds one number, and we write that number with no arrow.

### Why it is correct

We cut only where one more than the current number is missing. No block could cross that point, so every cut is forced. Making only forced cuts gives the fewest blocks.

The last number has no next one, so the end of the list must close a block too. A version that writes only at a break returns nothing for `[7]`.

### The trap: measuring from the first number

A block grows from its last number, not its first. The version below lets a number join only if it is at most one more than the block's first number. Watch what happens to 3 in `[1, 2, 3, 9]`.

<figure data-figure="from-first"></figure>

There is a smaller trap at the edges of the integer range. From -2147483647 to 2147483647 is a gap that doesn't fit in 32 bits. Subtracting them wraps to -2, and a test for "at most one" would join them. The C++ and Java code avoids this by adding one to the current number, in 64 bits.

### Cost

The loop looks at each number once, so it takes O(n) time. The answer holds at most one string for each number, so it takes O(n) space. Besides the answer, we keep only a few values.
