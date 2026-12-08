## Check every substring

Try every piece of the string: every start, every end. Test each piece for a repeated character and keep the longest one that passes. This is correct. With 50,000 characters there are over a billion pieces to test, so it is O(n³) time, far too slow.

## Extend from each start

Start at each position and walk right while the next character is new. Stop at the first repeat and remember the longest walk. This is fast for ASCII text, since a walk never passes 95 characters. But each start walks over characters that the previous start already checked.

## Slide a window

Keep a window from `left` to `right`, with no repeats inside. Also keep the last position of each character. Move `right` one step at a time. If the new character was last seen inside the window, move `left` just past that earlier copy. An old copy behind `left` is ignored, so `left` never moves back.

Take `dvdfz`:

| right | character | left | window | length | best |
|---|---|---|---|---|---|
| 0 | d | 0 | d | 1 | 1 |
| 1 | v | 0 | dv | 2 | 2 |
| 2 | d | 1 | vd | 2 | 2 |
| 3 | f | 1 | vdf | 3 | 3 |
| 4 | z | 1 | vdfz | 4 | 4 |

Each edge only moves forward, so the loop does constant work per character. The time is O(n). The space is O(k) for the k distinct characters, at most 95 for ASCII text.
