## Split into words and check each adjacent pair

Work on whole words, not characters. Split `text` on spaces to get a list of words. A match is a position `i` where `words[i]` is `first` and `words[i + 1]` is `second`. When that happens, the word at `i + 2` is one of the answers, so record it.

The last position worth checking is the third word from the end, which is why the loop runs `i` from 0 up to `len(words) - 3`. A pair at the very end has no word after it, so it is correctly skipped.

Matching has to happen on whole words. Searching the raw text for `first second` would also match inside a longer word: with `first = "a"`, the text `data good work` would match, because `data good` ends in `a good`.

The time is O(n), where n is the number of words, and the space is O(n) for the word list. The text is at most 1000 characters, so this is quick.

Walk through `text = "red fox jumps over red fox runs"` with `first = "red"` and `second = "fox"`:

| Position `i` | `words[i]` | `words[i + 1]` | Match? | Recorded |
|---|---|---|---|---|
| 0 | red | fox | yes | jumps |
| 1 | fox | jumps | no | |
| 2 | jumps | over | no | |
| 3 | over | red | no | |
| 4 | red | fox | yes | runs |

The result is `["jumps", "runs"]`.
