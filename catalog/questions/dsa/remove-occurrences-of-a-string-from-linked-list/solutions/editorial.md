## Rescan for the rightmost match

Copy the letters into a list. Find the rightmost place where `pattern` occurs, delete those letters, and search the whole list again for the rightmost match. Stop when a full search finds nothing. A removal can only create a new match across the gap it leaves, but this approach does not track where that is, so each round scans the whole list. With n letters and a pattern of length k, that is O(n^2) time in the worst case (each round costs O(n k) and removes k letters, so there are at most about n / k rounds) and O(n) space.

## Read from the end with a stack

Read the letters from the last to the first. Keep the letters you have not removed on a stack, with the newest (leftmost) letter on top. After each push, compare the top k letters with `pattern`. If they match, pop them.

Why this is enough: when you read from the end, every letter still to come sits to the left. The kept letters never contain a match, so any new match must include the letter just pushed. Checking the top after each push catches it, including matches that a removal creates.

On the first example, `head = [d, e, d, e, d, x]` and `pattern = ded`, reading from the end gives:

| Read | Stack (top first) | Action |
|---|---|---|
| x | x | none |
| d | d, x | none |
| e | e, d, x | none |
| d | d, e, d, x | top three are d, e, d: pop |
| e | e, x | none |
| d | d, e, x | none |

The stack ends as d, e, x. Each letter is pushed once and compared with at most k letters, so the total is O(n k) time and O(n) space.
