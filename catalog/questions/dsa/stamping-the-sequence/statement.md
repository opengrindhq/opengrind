You have a stamp with the letters of the string `stamp`, and a row with one spot for each letter of the string `target`. At first, every spot in the row shows `?`.

To press the stamp, choose a start position where the whole stamp fits inside the row. Each spot it covers now shows the stamp's letter there, whatever it showed before.

Find presses that make the row read `target`, using at most `10 × target.length` of them. Return their start positions, counted from 0, in the order you press them. The same start may be used more than once.

If no presses can make `target`, return an empty list. If several lists work, return any of them.

The picture shows one list that works for `stamp = "abc"` and `target = "aaabcbc"`: the row after each press, with the letters just pressed in green.

<figure data-figure="question"></figure>

## Constraints

- `1 <= stamp.length <= target.length <= 1000`
- `stamp` and `target` contain only lowercase English letters.
