## Counts over the bits

Every query asks about a sorted order, and every query changes it. Each result joins the collection too, so you can't know the stored values ahead of time.

The simplest way is to keep the values in a list. For each query of kind 2, sort it and read the k-th from the top. This is correct. But the list grows to 100,000 values, and up to 100,000 queries each sort it again. That is O(q² log q) time in the worst case.

We don't need the whole order. We need one value from it.

### Larger numbers show it in their top bits

Write the values in binary, with the same number of bits. Compare two of them from the left. At the first bit where they differ, the one with the 1 is larger, whatever follows.

So look at the top bit alone. Every value with a 1 there is larger than every value with a 0. If at least `k` values have the 1, the k-th largest is one of them. If fewer do, it is among the values with a 0, and the ones we stepped past come off `k`. Then ask the same question about the next bit.

To answer without reading the values, keep the counts ready. Each value is a path down a tree, with one bit for each level. Each node counts the values that pass through it. This tree is called a binary trie.

The picture below finds the 2nd largest in the first example. Watch `k`: it drops only when the walk steps past a 1 branch.

<figure data-figure="walk"></figure>

### Store every result

Storing a value adds one to each node on its path. A query of kind 2 does both jobs: it walks down to find `v`, then stores `(x ^ v) % 1000000007`. In code, `^` means XOR.

The picture below runs every query of the first example. Watch the last one: its result joins the tree like any other value. It repeats a stored value, and repeats need no special care: the counts just go up.

<figure data-figure="queries"></figure>

### Why it never misses

At each bit, the branch we leave is settled. Either all its values are smaller than the one we want, or all are larger and already taken off `k`. So the k-th largest is always below the node we stand on. After the last bit, only that value is left.

Thirty bits are enough. An input is at most 10^9, and the modulo keeps each result below 1000000007. Both are less than 2^30.

### Where it goes wrong

The tempting mistake is to output a result and not store it.

<figure data-figure="not-stored"></figure>

Two smaller slips:

- **Skipping the modulo.** In the test `mod-applied`, 10^9 XOR 15 is 1000000015. The right result is 8.
- **Going to the 1 branch only when it holds more than `k`.** Exactly `k` is enough. On `example-1` the strict version returns 5, and the right result is 3.

### Cost

Storing takes 30 steps and a walk takes 30 more, however many values are stored. That is O(30 q) time: about 6 million steps, in place of 100,000 sorts. Each stored value adds at most 30 new nodes below the root, so the space is O(30 q).
