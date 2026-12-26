You are given a singly linked list. Each node holds one lowercase letter, written as a number: `a` is 1, `b` is 2, and so on up to `z`, which is 26. You are also given `pattern`, a list of numbers written the same way.

Remove every copy of `pattern` from the list. A copy is a run of consecutive nodes that spell the pattern, read in list order. Always remove the copy that starts furthest right. After each removal the two sides of the gap join, and their letters may now spell `pattern`. That counts as a new copy. Keep removing until no copy is left.

<figure data-figure="question"></figure>

Copies can overlap, so the order of removal matters. Return the head of the updated list, or an empty list if no letters remain.

## Constraints

- `0 <= number of nodes <= 1000`
- `1 <= length of pattern <= 100`
- Every node value and every entry of `pattern` is an integer from 1 to 26.
