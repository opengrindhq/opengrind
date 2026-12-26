## Pattern

Greedy pairing after sorting both lists in opposite directions, proved by an exchange argument.

## Key insight

A value of `b` says how many times its partner is added. So the largest `b` value should get the smallest `a` value. If it has a larger one, trading the two never raises the total.

## Questions that lead there

1. Show `question`. What may move, and what must stay?
2. How would you find the smallest total with no cleverness at all? Show `every-order`, then step through it.
3. How many orders do 4 values have? What about 100,000?
4. In 8 × 9, how many times is the 8 added? So what does a value of `b` do to its partner?
5. Say 8 meets 5, and 3 meets 2. Would you trade the partners? Show `trade` one stage at a time.
6. In the last stage, why do more columns drop than rise? What if the two `b` values were equal?
7. So which `a` value should the largest `b` value get? And the next largest?
8. How do you find those values quickly? Show `pair-off`, then step through it.
9. `b` had to stay as it is. Why is it fine to sort a copy of it?

## Traps

- **Same direction.** Both lists are sorted from smallest to largest, so big meets big. Ask: "How many times is your biggest value added?" Let them run `worst-order`.
- **Using b as given.** Only a is sorted, and b is read in its given order. Ask: "Which b value gets your smallest a value?" Let them run `b-unsorted`.
- **A 32-bit total.** The pairs are right, but the sum wraps round past about two billion. Ask: "How big can the total get?" Let them run `overflow-small`.

## Prerequisites

- Sorting a list in either direction, and what it costs.
- When a sum needs a 64-bit integer.
- Saying why a greedy choice is safe, at least informally.
