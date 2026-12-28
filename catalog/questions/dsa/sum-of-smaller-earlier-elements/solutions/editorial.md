## Look back at every earlier building

Each building needs its own sum. Which earlier buildings belong in it changes with its own resistance.

The simplest way is to look back. For each building, go through all the ones before it and add those with strictly less resistance.

The picture below does this on the fourth example, `[7, 3, 9, 5, 7, 8, 9]`. Watch the second 7: the first 7 is equal, so it isn't blue.

<figure data-figure="look-back"></figure>

It is correct, because every earlier building is checked. But each sum starts again from the front of the row. With 100,000 buildings, that is about 5 billion checks. The time is O(n²), and the space is O(1) besides the answer.

## Store sums by rank in a Fenwick tree

Go through the buildings in order, and store each one after working out its sum. Then only earlier buildings are ever stored. What is left is one question: what do the stored resistances below `x` add up to?

### Give each resistance a rank

Resistances go up to a billion, but there are at most 100,000 different ones. Only their order matters. So sort the different values and number them from 1. That number is the rank. Now "strictly less than `x`" means every rank below the rank of `x`.

### Store sums for blocks of ranks

We could keep one total for each rank. Storing a building would be one step, but a sum might add up 100,000 totals. So we store ready-made sums over blocks of neighbouring ranks.

How many ranks does a block cover? Write its number as a sum of powers of two. The smallest one is the size, and the code gets it with `i & -i`. The picture below shows the blocks, then one sum and one building being stored.

<figure data-figure="blocks"></figure>

- **To sum the ranks up to `r`,** start at block `r`. Step down by the block's size until you reach 0.
- **To store a building of rank `r`,** start at block `r`. Step up by the block's size until you pass the last block.

This set of blocks is called a Fenwick tree, or binary indexed tree.

The picture below works out the same seven sums. In each step, the blue blocks cover exactly the columns left of the purple one.

<figure data-figure="read-blocks"></figure>

### Why it is correct

A sum steps from one block to the block that ends just before it. So the blocks it reads cover every smaller rank once, with no gap and no overlap. Storing a building raises every block that covers its rank, so the stored sums stay exact.

Equal resistances are the trap. The sum must stop at the rank before `x`. Starting at the rank of `x` itself adds the equal ones too. On `[5, 2, 5, 3]`, the third building would then get 7, not 2.

Sums can also pass the limit. Taking the modulo of each stored sum is safe, because it doesn't change the remainder of the total. In C++ and Java, add up the blocks in 64 bits, since several stored sums can pass 32 bits together.

### Cost

Sorting takes O(n log n). Then each building reads and raises at most about log n blocks, which is 17 for 100,000 ranks. So the time is O(n log n). The ranks and the blocks take O(n) space.
