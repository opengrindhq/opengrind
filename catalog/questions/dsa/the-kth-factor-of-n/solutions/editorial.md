## Test every number up to n

We want the factor in position `k`, but nothing tells us where the factors of `n` are. The simplest way is to test every number.

Go from 1 up to `n` and divide `n` by each number `d`. If nothing is left over, `d` is a factor, so add one to a count. We meet the factors in increasing order. So the one that brings the count to `k` is the answer.

The picture below looks for factor number 3 of 10. Watch the count: it moves only on a factor.

<figure data-figure="every-number"></figure>

If the loop ends before the count reaches `k`, there are too few factors, and we return -1. That happens for `n = 10`, `k = 5`, because 10 has only four factors.

This takes O(n) time, one division for each number, and O(1) space. With `n` at most 1,000 that is fast enough, so it is a fine first answer. But for a prime like 997, we test 995 numbers between its only two factors, 1 and 997.

## Pair each small divisor with its partner

When `d` divides `n`, the result `n ÷ d` divides `n` too. Call it the partner of `d`. So one test can find two factors.

The picture below puts each factor of 16 over its partner.

<figure data-figure="partners"></figure>

As the factor grows, its partner shrinks, and they meet at the square root of `n`. A factor above the square root always has a partner below it. So testing the numbers up to the square root finds every factor.

The picture below runs this for 16. Small factors go in one list and partners in another. Watch the row close in from both ends: four tests settle all sixteen numbers.

<figure data-figure="close-in"></figure>

Now we have two lists, and `k` counts through both of them in increasing order. The small list is in that order already. The partners were found largest first, so we read them from the back.

<figure data-figure="join"></figure>

The answer is at position `k` of the joined list. In code that is index `k - 1`, because a list counts from 0. If `k` is larger than the length of the list, return -1.

### Why the order is right

Every number in the small list is at most the square root. Every number in the partner list is above it. So all the small factors come before all the partners, and each part is in increasing order.

The trap is a perfect square. The square root is its own partner, so it must be listed once. For `n = 16`, listing 4 twice gives 1, 2, 4, 4, 8, 16. Position 5 then holds 8, but the answer is 16.

### Cost

The loop stops at the square root, so it takes O(√n) time. For `n = 1000` that is 31 tests in place of 1,000. Each test adds at most one number to each list, so the space is O(√n).
