## Two lookup tables

Walk the two strings together, one position at a time. At each position you have a letter `a` from `s` and a letter `b` from `t`. Two things must stay true:

- Every time `a` appears, it is paired with the same `b`.
- Every time `b` appears, it is paired with the same `a`.

So keep two tables: one from letters of `s` to letters of `t`, and one back the other way. At each position, look up `a` in the first table and `b` in the second. If either already has a different partner, the strings differ and you can stop. Otherwise record the pair in both tables.

The second table is what catches two different letters sharing one partner. A letter may map to itself, so `a` equal to `b` is treated like any other pair.

Take `s = sour` and `t = fjwv`. The pairs are `s→f`, `o→j`, `u→w`, `r→v`. Each letter appears once, and each partner is new, so the strings match.

Now take `s = moon` and `t = qzzq`. The first two pairs are `m→q` and `o→z`. The third pair is `o→z` again, which is fine. The fourth pair is `n→q`. The letter `q` already belongs to `m`, so the check on the reverse table fails and the answer is `false`.

Each position does a fixed amount of work, so the time is O(n). The tables hold at most one entry per distinct character, so the space depends on the alphabet, not the length.
