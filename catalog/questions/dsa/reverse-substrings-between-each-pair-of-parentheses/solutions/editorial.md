## Reverse each pair as it closes

Keep a stack of letter lists. The bottom list holds the letters outside every pair. An opening bracket starts a new list on top. A closing bracket takes the top list, reverses it, and adds its letters to the list below.

Walk through example 3, `(p(q(r)s)t)`. The lists go: `[p]`, then `[p]` and `[q]` on top. The pair around r closes into `[r]`, which joins `[q]` to give `[q, r]`. Then s is added, giving `[q, r, s]`. That pair closes, reversed to `[s, r, q]`, and joins `[p]`. Then t is added. The outer pair closes, and its reversed letters give tqrsp.

A letter is reversed once for each pair around it, so the work grows with the nesting depth. The length is at most 2000, so this is fast enough. It takes O(n^2) time in the worst case and O(n) space.

## Jump to the partner and turn around

Match the brackets first, with a stack of positions. Each closing bracket is paired with the last opening bracket still open. Now walk the string once, from the left, with a step of +1.

Letters are copied as you pass them. When you reach a bracket, jump to its partner and flip the step to -1. Walking back through a pair copies its letters in reverse. When you reach the other bracket of that pair, jump back and flip the step again. Each letter is copied once, so the walk takes O(n) time and O(n) space for the partner table.

On example 2, `a(bc)d`, the bracket at position 1 jumps to position 4 and the walk goes left. It copies c and b, then reaches the bracket at position 1 again, jumps to 4, and turns right to copy d. The result is acbd.
