A rooted tree has `n` nodes numbered from `0` to `n - 1`, and node `0` is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is `-1`. Node `i` carries the lowercase letter `s[i]`.

For a node `x`, build a string this way. First build the string for each child of `x`, taking the children in increasing order of their numbers, and put those strings one after another. Then add the letter of `x` at the end. A leaf's string is just its own letter.

For every node, decide whether its string is a palindrome, meaning it reads the same forwards and backwards. Return a list of booleans, where entry `i` is true when the string for node `i` is a palindrome.

## Constraints

- `n == parent.length == s.length`
- `1 <= n <= 10^5`
- `parent[0] == -1`
- `0 <= parent[i] <= n - 1` for every `i >= 1`
- `parent` describes a valid tree rooted at node `0`.
- `s` consists of only lowercase English letters.
