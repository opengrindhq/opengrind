## Collect afresh for every index

You may operate as often as you like, in any order. That is far too many orders to try. So ask something smaller: what is the most one element can collect?

An OR never turns a bit off. Taking in more can only keep a value the same or raise it, so each element should take in everything it can reach.

Index 4 can take in index 2. If index 2 took in index 0 first, index 4 gets that too. So an index can collect every second element before it, back to index 0 or 1. It can never get the others, because each operation reaches exactly two places back.

The simplest way is to work this out for each index from the start. The picture below does that on the first example. Each step fills one row, and the last column is the OR of the row.

<figure data-figure="collect-afresh"></figure>

It is correct, but the rows repeat each other. The row of index 4 is the row of index 2 with one more value. For 100,000 elements that makes about 2.5 billion ORs. The time is O(n²), which is too slow. The space is O(1).

## Running OR per parity

The repeated row is the way out. Once index 2 has collected everything before it, index 4 needs only one OR to get it all. The picture below follows the value at index 0 as it travels.

<figure data-figure="two-chains"></figure>

So go through the array once, from left to right. Even and odd indices never mix, so keep two running ORs, one for each. Even or odd is called the parity of the index.

At each index, OR the element into the running OR of its parity. The result is the most this element can reach. Keep the largest result.

The picture below runs this. Watch the arrow: it brings everything collected two places back.

<figure data-figure="one-walk"></figure>

The answer is 9, from index 3. Brute force made nine ORs on this array. The walk made five, one for each element.

### Why it's correct

No element can do better than its running OR. Its bits can only come from its own value and from every second element before it, and the running OR holds all of those.

Every element can also get there. Operate on index 2, then 3, then 4, up to the end. When we reach an index, the element two places back already holds its own best value.

### The trap

It is easy to OR each element with the original value two places back and stop. The picture below does that on `a = [1, 1, 2, 1, 4]`.

<figure data-figure="one-hop-only"></figure>

Index 4 never gets the 1 from index 0. The mistake returns 6, but the answer is 7.

A single running OR for the whole array fails the other way. On the first example it mixes the two chains and returns 15, a value no element can hold.

### Cost

Each element takes one OR and one comparison, so the time is O(n). Two running ORs and the best value are all we store, so the space is O(1).
