## Scan the memory row

An owner can hold several blocks, and any block can be freed at any time. So the free units end up scattered in gaps of different lengths. `allocate` needs the leftmost gap that is long enough, and `free_memory` needs every unit of one owner.

We could keep a list of blocks and a list of gaps. Then every call has to split gaps, or join them again when a block between two of them is freed. That is easy to get wrong.

The row is short, though. With at most 1,000 units and 1,000 calls, looking at every unit on every call is about a million steps. **So store one number per unit, its owner's id, with 0 for free, and work everything else out by looking along the row.**

The picture below makes every call of the third example. Watch the second-to-last call: owner 7 holds two separate blocks, and both go at once. Then the last call asks for 3 units. Three are free, but not side by side.

<figure data-figure="owners"></figure>

### Finding a block

A block needs `size` free units side by side. Walk from the left and keep a count, `run`, of the free units side by side that end at the current unit. A free unit adds one. A unit in use sets the count back to 0, because no block can cross it.

The first time `run` reaches `size`, the block is found. It ends at `i`, so it starts at `i - size + 1`. If the row ends first, return -1.

The next picture steps through the `allocate` calls, one unit at a time. Green marks the units counted so far. Watch what a unit in use does to them.

<figure data-figure="find-block"></figure>

### Freeing an owner

`free_memory` walks the whole row. It sets each unit that holds the id to 0 and counts it. It can't stop after the first block, because the owner may have another one further right. Gaps next to each other join by themselves: they are just zeros side by side.

<figure data-figure="clear-owner"></figure>

### Why it's correct

At each unit, `run` is the longest stretch of free units ending there. So `run` reaches `size` exactly where a block of that size can end. We go from the left and stop at the first such place, so no block that starts earlier was missed.

The near miss is to count all the free units and take the first `size` of them. On `scattered-free`, two units are free with a unit in use between them. That version hands out both as one block and returns 1, but the answer is -1.

<figure data-figure="split-block"></figure>

Setting the count to 1 at a unit in use is a smaller slip. That unit then counts as part of a block, and an owner can lose it. In `example-2`, owner 9 is given unit 0, which owner 4 already holds.

### Cost

Each call passes over the row once. Filling a block adds at most `size` more writes, and only when the block fits in the row. That is O(n) time per call. The row holds one number per unit, so it takes O(n) space.
