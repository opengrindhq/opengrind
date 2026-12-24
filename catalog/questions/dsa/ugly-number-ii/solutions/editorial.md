## Test each integer in turn

Checking one integer is easy. Finding the next ugly number is the hard part, because nothing says how far away it is.

The simplest way is to count upward and test every integer. Divide out every 2, 3 and 5. If 1 is left, the integer had no other prime factor, so it is ugly. Stop at ugly number `n`.

The picture below does this for `n = 7`. Look at what happens at 7.

<figure data-figure="each-integer"></figure>

It is correct, because no integer is skipped. But only one test was wasted here, and that changes fast. Ugly numbers thin out as they grow. Number 1,690 is 2,123,366,400, so the loop tests more than 2 billion integers to find 1,690 of them.

The time is O(X), where X is the answer. The divisions add only a constant amount per integer on average. The space is O(1).

## Build the list with three pointers

We want to go from one ugly number straight to the next, with no testing in between.

Take any ugly number after 1. It has a factor of 2, 3 or 5. Divide by that factor, and what is left is a smaller ugly number. So every ugly number after 1 is an earlier one times 2, 3 or 5. The list can be built from itself.

Write the list along the top, and three rows under it: the list times 2, times 3 and times 5. The list rises, so each row rises. The smallest product still to come is therefore the first one not yet taken in some row. That leaves only three products to compare.

The picture below runs it on the same example. Blue products wait, and the green one joins the list. Watch the fifth step, where two rows offer the same number.

<figure data-figure="three-rows"></figure>

In code, one pointer per row remembers which place in the list that row multiplies next. That is why the method is called three pointers. It is also dynamic programming, since each answer is built from earlier ones.

### Why nothing is missed or repeated

Every later ugly number is a product in one of the rows. Each row offers its smallest product not yet taken, and we take the smallest of those three. So no ugly number is passed over.

A number can sit in two rows, as 6 does: 2 × 3 and 3 × 2. So move every pointer that offered the number, not only one. If just one moves on a tie, 6 is listed twice, and later ties are too. On `n = 11` that mistake returns 10, but the answer is 15.

A number can sit in all three rows too. The number 30 is 2 × 15, 3 × 10 and 5 × 6. Three separate `if` checks handle every case.

### Cost

Each new number takes three products and three comparisons, however large it is. So `n` numbers take O(n) time. For `n = 1,690` that is about 1,700 short steps, not 2 billion tests. The list itself takes O(n) space.
