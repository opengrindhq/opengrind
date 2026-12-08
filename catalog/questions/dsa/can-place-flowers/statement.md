A garden path has a row of plots, one after another. Each plot either holds a flower (1) or is empty (0). Flowers must never touch: a new flower can go into an empty plot only when the plots on both sides of it are empty. The ground beyond either end of the row counts as empty.

Given the row and a number n, decide whether n new flowers can be planted without breaking that rule. The row you are given already follows the rule.

Return `true` if they all fit and `false` otherwise.

## Constraints

- `1 <= flowerbed.length <= 20000`
- Each `flowerbed[i]` is `0` or `1`.
- No two flowers in `flowerbed` touch.
- `0 <= n <= flowerbed.length`
