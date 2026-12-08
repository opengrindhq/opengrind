## Count from the smallest value up

A tree's root is one value, and its two children must multiply to it. So the number of trees with a given root depends only on the trees for its children, and those children are smaller values. Sort the values and count them from the smallest up. Each count is ready before any larger value needs it.

For a value `x`, look at every smaller value `a` in the list that divides `x`. Its partner is `b = x / a`, which must also be in the list. That pair gives `trees(a) * trees(b)` trees, since any tree for `a` can sit on the left and any tree for `b` on the right. The swapped pair `(b, a)` is found separately when the loop reaches `b`, so both orders count. A value can also pair with itself when `a * a = x`, and that pair is found once.

Add 1 for the tree that is just `x` on its own. Store the count for `x`, and add it to the total. Keep counts modulo 1000000007, and multiply in a wider integer, because two counts can each be close to the modulus.

Take `arr = [2, 3, 6, 12]`:

| Value | Pairs found (left, right) | Trees |
|---|---|---|
| 2 | none | 1 |
| 3 | none | 1 |
| 6 | (2, 3), (3, 2) | 1 + 1 + 1 = 3 |
| 12 | (2, 6), (6, 2) | 1 + 3 + 3 = 7 |

The total is 1 + 1 + 3 + 7 = 12.

Each value checks the values below it, so there are about n squared checks: O(n^2) time. The counts take O(n) space.
