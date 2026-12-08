## Build words one group at a time

Start with a single empty word. Read the string from left to right. A plain letter adds that letter to every word built so far. A group in braces adds one copy of each word for every option: each word is extended by `a`, then by `b`, and so on.

Because the groups do not affect one another, growing the list one group at a time produces every word the string stands for, and no word twice. When the string ends, sort the list once, since the build order follows the order the options were written and need not be sorted.

On the first example, `s = "{a,b}c{d,e}f"`:

| Read | Words so far |
|---|---|
| start | `""` |
| `{a,b}` | `a`, `b` |
| `c` | `ac`, `bc` |
| `{d,e}` | `acd`, `ace`, `bcd`, `bce` |
| `f` | `acdf`, `acef`, `bcdf`, `bcef` |

These four are already sorted, so the answer is `acdf`, `acef`, `bcdf`, `bcef`.

The number of words is the product of the option counts, and each word has at most 50 letters. The build takes time proportional to the total size of the output. Sorting adds a log factor on the number of words. Space is the size of the output.
