## Read the bits from the right

`n` arrives as a plain number, so its 1 bits and their positions are hidden. We have to find them, and then know which ones are neighbours.

The direct way is to list the position of every 1 bit and compare every pair. For each pair we check that no other 1 lies between the two. A number up to `10^9` has at most 30 bits, so that is a few hundred pairs at worst. It is fast enough here, but most of those pairs aren't neighbours, and we measure them only to throw them away.

Read the bits in order and the wasted pairs disappear. **When we reach a 1, its only neighbour among the bits already read is the latest 1 before it.** Every older 1 has that one in between. So we remember a single position, called `last` in the code.

Reading a bit takes two small operations. `n & 1` gives the lowest bit of `n`. Then `n >>= 1` drops that bit and moves the others one place to the right. `position` counts how many bits have been dropped, so it is the position of the bit being read.

The picture below reads 35, which is `100011` in binary. At each 1 after the first, watch the bracket reach back to the orange bit. Then see which position the table remembers.

<figure data-figure="scan"></figure>

### Why it is right

Every pair of neighbours has a left 1 and a right 1. When we read the left one, the latest 1 before it is the right one, so the pair is measured at that moment. That happens for every pair, and nothing else is ever measured. `best` keeps the largest of them.

The first 1 has nothing before it, so we only remember it. If no other 1 follows, `best` is still 0, which is the answer for numbers such as 1 or 64. Zeros need no special care. They move the position on, and the subtraction counts them.

### The traps

It is tempting to return the first distance found. The picture below does that with 35, the test `trap-low-pair`. It stops at 1 and never reads the pair that is 4 apart.

<figure data-figure="first-pair"></figure>

Keeping the smallest distance fails on the same test, again with 1.

Another slip is to set `last` only once, at the first 1. Every distance is then measured from there, across the 1 bits in between. On 35 that gives 5 instead of 4.

### Cost

There is one step for each bit of `n`, at most 30 here. That is O(log n) time, because a number has about log2(n) bits. We keep three small numbers whatever `n` is, so the extra space is O(1). Listing the positions first would need a list of up to 30 of them, and comparing every pair a few hundred checks.
