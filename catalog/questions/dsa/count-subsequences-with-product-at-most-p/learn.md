## Pattern

Counting subsequences by their product, a form of dynamic programming. Keep how many choices of the values so far have each product up to the limit, and add one value at a time.

## Key insight

Every value is at least 1, so a product never shrinks, and one past the limit can be dropped for good. Every choice either leaves the new value out or takes it. So the new count for a product `v` is its old count plus the old count for `v / x`, when `v` is a multiple of the new value `x`.

## Questions that lead there

1. Show `question`. Can you find two values that fit together, and two that don't?
2. How would you count them with no cleverness at all? Show `every-choice`, then step through it. What does one more value do to the number of columns?
3. Look at the last two columns of that picture. Once a product is past the limit, can another value bring it back?
4. Say 40 choices have product 7, and a new 3 arrives. What do you know about product 21, without listing any of them?
5. So which products need a count, and what else about the choices do you need to keep?
6. Before any value, which product can you make, and in how many ways?
7. Now add a value. Which two old counts make the new count for a product? Show `counts`, then step through it.
8. Can a choice be in both of those counts, or in neither?
9. Each row reads only the one above. If you keep a single row, which old count must not have changed yet?
10. So in which order do you visit the boxes? Show `down`, then step through it.
11. What does a 1 do to a product, and to its count? Show `ones`, then step through it.
12. What if we removed repeated values first? Show `merged`, then step through it.

## Traps

- **Merging equal values.** Ask: "Are two 2s at different positions the same subsequence?" Let them run `repeated-pair`.
- **Using a value twice.** Walking the boxes upward reads a count this value has just changed. Let them run `repeated-pair`, which then gives 5, not 3.
- **Treating the limit as strict.** Ask: "Does a product equal to the limit count?" Let them run `exact-bound`.
- **Counting the empty choice.** It is needed to start, but it is not a subsequence. Let them run `single-over`.
- **Forgetting the modulo.** Thirty 1s already pass 10^9 + 7. Let them run `ones-modulo`.

## Prerequisites

- Arrays and nested loops.
- Multiples and remainders.
- Working out a count from smaller counts.
- Taking a sum modulo a number.
