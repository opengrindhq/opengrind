## Recount every substring

Take each substring in turn and count its letters from scratch. The beauty is the largest count minus the smallest count, looking only at letters that appear. Add up all the beauties.

There are about n²/2 substrings, and each one is counted letter by letter, so the total work is O(n³) time. Space is O(1) for the counts, since there are only 26 letters. At the limit of 500 letters this is still fast enough, so it is a fair first answer. The next step matters for longer strings.

## Grow each substring one letter at a time

Fix where a substring starts. Move its end one letter to the right, add that letter to the 26 counts, and read off the beauty. Then move on to the next end. When the end runs out, start again from the next position.

Neighbouring substrings differ by one letter, so only one count changes per step. The beauty is read from the counts that are above zero, so absent letters never reach the minimum.

Walk through `s = "abab"` and list the substrings with a non-zero beauty:

| Substring | Counts | Beauty |
|---|---|---|
| `aba` | a: 2, b: 1 | 2 - 1 = 1 |
| `bab` | b: 2, a: 1 | 2 - 1 = 1 |
| every other substring | one letter, or equal counts | 0 |

Adding the two non-zero beauties gives 2.

Each start has at most n ends, and each step reads at most 26 counts: O(n² · 26) time, O(26) space. At the limit of 500 letters that is about 125,000 substrings, so roughly 3 million count reads.
