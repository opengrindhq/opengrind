Two players each pick an integer from 1 to `n`. The rival has already picked `rival`. You now pick a number `a` from 1 to `n`. You may pick the rival's number too.

Then a number `C` from 1 to `n` is drawn at random, with every value equally likely. The player whose number is closer to `C` wins. If both are the same distance from `C`, the rival wins.

So you win for a given `C` exactly when `|C - a| < |C - rival|`. Return the `a` that gives you the largest chance of winning. If several numbers give the same largest chance, return the smallest of them.

The picture shows the second example, where `n` is 10 and the rival picked 7.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rival <= n <= 10^9`
