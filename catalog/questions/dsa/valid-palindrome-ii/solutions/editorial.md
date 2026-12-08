## Try every removal

If the string already reads the same both ways, the answer is yes. Otherwise remove each letter in turn, and check whether what is left reads the same both ways. Each check takes O(n) time and there are `n` removals, so this is O(n^2) time. Each removal builds a new string, so it uses O(n) extra space.

## Walk in from both ends and allow one skip

Compare the first and last letters. If they match, move both pointers inward and keep going. When two letters differ, that mismatch is the only place a removal can help. One of the two letters must be the stray one, so check the two options: the string without the left letter, and the string without the right letter. If either reads the same both ways, the answer is yes.

Take `s = "abcdba"`:

| Left | Right | Letters | Action |
|---|---|---|---|
| 0 | 5 | a, a | match, move inward |
| 1 | 4 | b, b | match, move inward |
| 2 | 3 | c, d | mismatch: try removing c, then try removing d |

Removing the c leaves `abdba`, which reads the same both ways, so the answer is yes.

Each letter is looked at a constant number of times, so this is O(n) time. It only keeps indices, so it is O(1) space.
