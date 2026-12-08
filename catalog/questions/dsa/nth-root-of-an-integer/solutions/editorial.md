## Scan up from 1

Try `x` = 1, 2, 3 and so on. Raise each `x` to the power `n` and compare it with `m`. Return `x` when the power equals `m`, and return -1 once the power passes `m`. This is correct. For `n` of 2 or more it stops early: a square root of a billion is about 31,623, so there are few candidates. For `n` = 1, though, the root can be `m` itself, and the scan tries up to a billion values. Time is O(m) when `n` is 1, and about O(n × m^(1/n)) otherwise. Space is O(1).

## Binary search on the root

The power of a guess grows as the guess grows, so the guesses can be searched like a sorted list. Keep a `low` and a `high` guess, starting at 1 and `m`. Test the middle guess: raise it to the power `n`, but stop multiplying once the product passes `m`. If the power equals `m`, that guess is the answer. If the power is too small, move `low` past the middle. If it is too big, move `high` below the middle. When the range is empty, there is no whole root.

Walk through `n` = 2 and `m` = 16. The range is 1 to 16 and the middle is 8. Eight squared is 64, too big, so `high` becomes 7. The middle of 1 to 7 is 4, and 4 squared is 16. Return 4.

Time is O(n log m): about 30 tests, each multiplying at most `n` times. Space is O(1).
