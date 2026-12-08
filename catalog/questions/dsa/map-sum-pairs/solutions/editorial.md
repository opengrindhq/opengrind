## Scan every stored key on each sum

Keep each key with its value. For a sum, go through every key, and add up the values of those that start with the prefix. Inserting is a single assignment, so it is O(1). A sum checks every stored key, so it costs O(k times L) for `k` keys of length up to `L`.

This is correct, and with at most 50 calls the work is tiny. It is the simplest version to write first.

## Store running sums along a trie

Build a tree with one level per letter. Each node stands for a prefix, and each full key ends at its own node. Every node also keeps the total of all the values stored at or below it.

- `insert(key, val)` works out how much the value changed, which is the new value minus the old one for that key (zero if the key is new). It adds that change to every node on the key's path, so each total stays right.
- `sum(prefix)` walks down the tree along the prefix's letters. If a letter is missing, nothing starts with the prefix, so the answer is 0. Otherwise the answer is the total at the node reached.

On the first example, `car` 5 then `cart` 7, then `sum("ca")`: the node for `c`, then `a`, holds 5 after the first insert. The second insert adds 7 to every node on the path `c`, `a`, `r`, `t`, so the node for `ca` holds 12. The answer is 12.

Each insert walks one key, O(L). Each sum walks one prefix, O(P). Both are small here, since keys and prefixes are at most 50 letters.
