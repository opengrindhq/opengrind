Two players each pick a whole number from 1 to `n`. The rival has already picked `rival`, and you now pick a number `a` from 1 to `n`.

Then a number `C` is chosen at random from 1 to `n`, with every value equally likely. The player whose number is closer to `C` wins. If both numbers are the same distance from `C`, the rival wins.

So you win for a given `C` exactly when `|C - a| < |C - rival|`. Return the number `a` that makes your chance of winning as large as possible. If several numbers give the same largest chance, return the smallest of them.

## Constraints

- `1 <= rival <= n <= 10^9`
