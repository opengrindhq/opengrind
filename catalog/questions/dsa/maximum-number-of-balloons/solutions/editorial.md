## Cut one word at a time

Try to spell one copy of `balloon` from the letters you have. If you can, remove the letters it used and try again. Stop at the first copy you can't spell. The number of copies made is the answer.

This is correct, because each copy is spelled from whatever letters remain. But every attempt scans the text again, so the work is O(k × n) time for an answer k and a text of length n, and O(n) space for the working copy.

## Count letters, then take the limit

The order of the letters doesn't matter. Only the count of each letter does. One copy needs one `b`, one `a`, one `n`, two `l` and two `o`. So if the text has `c` letters of one kind, that kind allows `c` copies when one is needed, and `c` divided by two when two are needed.

The answer is the smallest of those limits. The letter that runs out first sets the number of copies.

On the first example, `text = "onoball"`:

| Letter | In the text | Needed per copy | Copies this letter allows |
|---|---|---|---|
| b | 1 | 1 | 1 |
| a | 1 | 1 | 1 |
| n | 1 | 1 | 1 |
| l | 2 | 2 | 1 |
| o | 2 | 2 | 1 |

The smallest limit is 1, so the answer is 1.

Counting takes one pass over the text, and the five limits are constant work: O(n) time, O(1) space, since there are only 26 letters.
