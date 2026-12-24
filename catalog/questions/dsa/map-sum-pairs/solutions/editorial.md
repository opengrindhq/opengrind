## Scan every stored key on each sum

A key is stored whole, but a sum asks about the way it starts. Nothing in a plain list of keys says which ones start the same.

The simplest way is to keep each key with its value in a hash map, a store that finds a value by its key. An insert is one write. A sum reads every key and adds up the values of those that start with the prefix.

The picture below runs the third example. On each sum, every key is tinted, because every key is read: green if it matches, blue if it doesn't.

<figure data-figure="scan"></figure>

It is always right, because every sum starts from the stored values. With at most 50 calls it is also fast enough here.

But the work grows with the number of keys. A sum over `k` keys, with a prefix of `P` letters, costs O(k × P) time. With a million keys stored, every sum reads a million keys. An insert costs O(L) for a key of `L` letters, and the space is the letters stored.

## Store running sums along a trie

A sum throws its answer away, so the next one starts again. We could keep the total for each prefix ready instead. Then an insert must bring the totals of its key's prefixes up to date.

A key of `L` letters has only `L` prefixes, and each is the one before it plus a letter. So store the letters as a tree, with one node per letter. A key's prefixes are the nodes on its path from the root, and keys that start the same share those nodes. This tree is called a trie, or prefix tree. Here each node also keeps a total: the sum of the keys that pass through it or end at it.

### Insert the change

An insert follows its key's letters and adds to the total at each node. What it adds is the change in the key's value: the new value minus the old one, or minus 0 for a new key. So the current value of each key is kept too, in a hash map.

The picture below steps through the four inserts, one letter at a time. Watch the last two steps. The key `be` goes from 5 to 2, so each node on its path gets −3.

<figure data-figure="letters"></figure>

### Read the total

A sum walks down the letters of its prefix and returns the total where it stops. If a letter has no node, no key starts that way, and the answer is 0.

The picture below runs all seven calls. After the overwrite, `sum("be")` walks the same two nodes as before and reads 9 instead of 12.

<figure data-figure="totals"></figure>

### Why it is correct

A key passes through a node, or ends at it, exactly when it starts with the letters on the path to that node. So each node's total covers every key with that prefix and no other. An insert keeps this true, because it changes only one key's value, and it adds that change at every node on the key's path.

The trap is adding the whole new value on an overwrite. Then the old value is still counted. In the `overwrite-trap` test, `same` goes from 5 to 1, and that slip answers 6 instead of 1.

### Cost

An insert takes one step per letter of its key, O(L). A sum takes one step per letter of its prefix, O(P). Neither depends on how many keys are stored. The space is one node for each letter not shared with an earlier key, plus the hash map of values. Both are at most the total letters stored.
