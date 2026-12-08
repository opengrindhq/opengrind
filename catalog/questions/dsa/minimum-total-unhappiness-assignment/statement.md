Let n be the length of `happiness`. There are n guests and n service slots, numbered 1 to n. Guest i has happiness value `happiness[i]`, with indices starting at 0.

Give each guest exactly one slot, so that no slot is used twice. A guest served at slot `x` has unhappiness `|happiness[i] - x|`.

Return the smallest total unhappiness possible over all ways to give out the slots.

## Constraints

- `1 <= happiness.length <= 1000`
- `1 <= happiness[i] <= happiness.length`
