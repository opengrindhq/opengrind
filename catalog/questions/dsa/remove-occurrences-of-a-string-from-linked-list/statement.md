You are given a singly linked list. Each node holds one lowercase letter, written as a number: `a` is 1, `b` is 2, and so on up to `z` is 26. You are also given `pattern`, a list of numbers written the same way.

Remove every occurrence of `pattern` from the list. An occurrence is the pattern spelled by consecutive nodes, read in list order. Work from the end of the list: first remove the occurrence that starts furthest right. After each removal, check the whole list again, because the letters on either side of the gap may now spell `pattern`. Keep removing until no occurrence is left.

Occurrences can overlap, so the order of removal matters. Return the head of the updated list, or an empty list if no letters remain.

## Constraints

- `0 <= number of nodes <= 1000`
- `1 <= length of pattern <= 100`
- Every node value and every entry of `pattern` is a whole number from 1 to 26.
