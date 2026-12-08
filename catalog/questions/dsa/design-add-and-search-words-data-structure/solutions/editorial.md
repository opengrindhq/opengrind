## Scan every word

Keep the added words in a list. A search goes through the list and checks each word of the same length, letter by letter. A dot in the query matches any letter. Adding is O(1). A search costs O(W * L), where W is the number of stored words and L the word length. This is correct and short, and it is fine for a few words. With 5,000 long words and 5,000 searches that share a long start, it makes over a hundred million letter checks, which is too slow.

## Store the words in a prefix tree

Give each node one child per letter, and a flag that says a word ends at the node. Adding a word follows the letters from the root, creating a node where one is missing, and sets the flag at the end. Words that start the same way share their first nodes.

A search also follows the query from the root. A letter follows the one child with that letter, and fails if there is none. A dot tries every child and succeeds if any of them leads to a match. The search succeeds when the query is used up and the node reached has its flag set. Adding costs O(L). A search only visits nodes that can still match, and with at most two dots that is at most 26 squared branches for each walk, so the cost is O(26^2 * L) in the worst case.

On the example `cat`, `cart`, a search for `c.t` goes: `c` leads to the node for c, the dot tries each child of that node, and `t` after `ca` finds the flag set on `cat`. The answer is true.
