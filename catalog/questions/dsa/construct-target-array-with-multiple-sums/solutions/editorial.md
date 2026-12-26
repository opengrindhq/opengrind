## One move per round

Building forward is guesswork. At every move you may change any entry, and the choices multiply. With 50,000 entries we can't try them all.

The finished array says more. The picture below takes the last move of the first example, then takes it back. Watch how the new entry compares with the others.

<figure data-figure="last-move"></figure>

A move sets an entry to the sum of everything, its own old value included. That old value is at least 1. So the new entry is larger than all the others put together.

Only one entry can be that large. So the largest entry was set last, and before that it held `largest - rest`, where `rest` is the sum of the others. There is no choice to make, so there is nothing to guess.

Undo that move and look again. Stop with true when the largest entry is 1, because the array is all ones. Stop with false when the largest entry is no more than `rest`: no move leaves such an array. The picture below runs this on the first example.

<figure data-figure="one-at-a-time"></figure>

Each round needs the largest entry, so keep the entries in a max-heap, which always gives the largest first. Keep a running total too, so `rest` is one subtraction.

This is correct, but it can be slow. For `[1000000000, 1, 1]` each undo takes away only 2. That is about 500 million rounds, each costing O(log n) for the heap. The heap takes O(n) space.

## Many moves per round

All those slow rounds hit the same entry. The others don't change, so each round takes the same `rest` away. The picture below shows it on `[7, 1, 1]`.

<figure data-figure="many-at-once"></figure>

Taking `rest` away until less than `rest` is left is a division. What remains is `largest % rest`. One round now does the work of all of them.

A remainder of 0 needs care. The picture below shows why it usually means false.

<figure data-figure="nothing-left"></figure>

There is one exception. When the others add up to 1, there are two entries and one of them is 1. That can always be built, so both versions of the code return true at once. The picture below shows it on the test `pair-with-one`.

<figure data-figure="beside-a-one"></figure>

### Why nothing is missed

Every undo is forced, so there is only one way back. The division skips only arrays where the same entry is still larger than `rest`, and none of those is a place to stop. It could jump past an entry level with `rest`. That is a dead end unless `rest` is 1, when the array is all ones. The checks above answer both.

### The traps

One look at the largest entry is not enough. The picture below runs the full method on `[10, 3, 3]`, the test `one-step-trap`.

<figure data-figure="one-look-is-not-enough"></figure>

A single entry has no others, so `rest` would be 0. Answer it first: `[1]` is true and `[4]` is false. The total can also pass 32 bits, as in `all-at-limit`, so use a 64-bit number.

### Cost

The largest entry is more than half of the total, and its remainder is less than half of it. So each round removes at least a quarter of the total. After the first check passes, the total is under 2 billion, so there are at most about 75 rounds.

Each round takes one entry out of the heap and puts one back. With S for the sum of the target, that is O((n + log S) log n) time, building the heap included. Space is O(n).
