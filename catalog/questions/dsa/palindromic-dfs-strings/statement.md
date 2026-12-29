You are given a rooted tree with `n` nodes, numbered `0` to `n - 1`. Node `0` is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is `-1`. Node `i` holds the lowercase letter `s[i]`.

Every node has a string. To build it, take the strings of its children, in increasing order of child number, and join them. Then add the node's own letter at the end. A node with no children has just its own letter.

<figure data-figure="question"></figure>

Return a list of `n` booleans. Entry `i` is `true` if the string of node `i` is a palindrome, meaning it reads the same forwards and backwards, and `false` if not.

## Constraints

- `n == parent.length == s.length`
- `1 <= n <= 10^5`
- `parent[0] == -1`
- `0 <= parent[i] <= n - 1` for every `i >= 1`
- `parent` describes a valid tree rooted at node `0`.
- `s` consists of only lowercase English letters.
