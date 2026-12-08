## Check each edit against the original, then join the pieces

Every edit looks at the original string, so the edits cannot affect each other. Start by checking each one: does its source appear in the original string starting at its index? Keep only the edits that match, and remember each one's index, source length and target.

Matched stretches never overlap, so the answer can be built in a single walk along the original string. Copy the text that lies between two matches unchanged, then put in the target of the match that comes next. Once the matches run out, copy the rest of the string.

Checking one edit costs at most the length of its source, so all the checks together cost the total length of the sources. Building the answer costs the length of the string plus the total length of the targets, and ordering the matches by index adds O(k log k).

On the first example, `s = "vwxyz"`, with edits at index 0 (`"vw"` to `"ab"`) and index 3 (`"yz"` to `"q"`):

| Edit | Index | Source at that index | Matches? | Replacement |
|---|---|---|---|---|
| 1 | 0 | `vw` | yes | `ab` |
| 2 | 3 | `yz` | yes | `q` |

Copy the untouched text between the matches: the `x` at index 2. The result is `ab` + `x` + `q`, which is `abxq`.
