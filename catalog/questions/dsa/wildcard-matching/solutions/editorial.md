## Try every length for each star

Walk the text and pattern together. Letters and question marks are matched one at a time. When the pattern reaches a star, the star can take any run of characters from the current spot to the end of the text, so try each length in turn and recurse on what is left of the pattern.

This is correct, but the choices multiply. Each star can branch over up to 2,001 lengths, and the branches multiply from star to star. With k stars and a text of length n the time is O(n^k) in the worst case, which a pattern with a few dozen stars makes hopeless. The space is O(k) for the recursion.

## Greedy with the last star as the fallback

Keep one fallback: the most recent star, and the text position where it was tried. A star never needs to be reconsidered once a later star has matched, because the later star can absorb anything the earlier one would have taken.

Walk both strings. A letter or question mark that matches moves both forward. A star is noted, and the pattern moves past it with nothing taken yet. On a mismatch, the most recent star takes one more character, and the pattern restarts just after it. When the text runs out, skip any stars left at the end of the pattern. The answer is yes only if the whole pattern is used up.

On `s = "abcde"` and `p = "a*e"`:

| Text position | Pattern position | Action |
|---|---|---|
| 0 | 0 | `a` matches; both advance |
| 1 | 1 | star noted at text 1 |
| 1 | 2 | `e` does not match `b`; the star takes `b` |
| 2 | 2 | `e` does not match `c`; the star takes `c` |
| 3 | 2 | `e` does not match `d`; the star takes `d` |
| 4 | 2 | `e` matches `e`; the pattern is used up |

The answer is `true`.

The time is O(m·n) in the worst case, with m and n the two lengths, since each star can be revisited up to n times. Usually it is close to O(m + n). The extra space is O(1).
