You are given a list of words. Each word may have its letters put in any order, and each word can get its own order.

Insert the arranged words into a trie. The trie starts with one root node. Each word adds one node for every prefix of it that is not already in the trie. Count the root too.

Return the fewest nodes the trie can have, after you choose the orders.

## Constraints
- `1 <= words.length <= 5`
- `1 <= words[i].length <= 4`
- Each word uses only the letters a, b and c.
