## Filter every string of the right length

Each answer has n opening and n closing parentheses, so 2n characters. Try every string of 2n characters made of the two kinds, and keep the ones that are well-formed: no prefix with more closing than opening characters, and equal totals at the end. The check is correct, but there are 4^n strings to try, most of which can never be valid. For n = 8 that is 65,536 strings of 16 characters: O(4^n × n) time, and O(n) extra space besides the output.

## Backtracking with two counts

Build the string one character at a time, keeping how many openings and how many closings have been used so far. An opening is allowed while fewer than n have been used. A closing is allowed only when there are more openings than closings, so it always has a partner. Every string built this way is valid, so every branch leads to an answer.

Walk through `n = 2`. Start from the empty string, with no characters used.

| Current string | Next choice | Legal? | Result |
|---|---|---|---|
| `` | `(` | yes | `(` |
| `(` | `(` | yes, one opening is still spare | `((` |
| `((` | `)` | yes, two openings are waiting | `(()` then `(())` |
| `(` | `)` | yes, one opening is waiting | `()` |
| `()` | `(` | yes | `()(` then `()()` |

Two answers: `(())` and `()()`. The cost tracks the output: the number of answers is the Catalan number for n, and each answer takes 2n steps to build, so the time is O(n × C_n) and the extra space is O(n) for the recursion.
