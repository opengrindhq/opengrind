## Find the factors in pairs

Adding up factors is easy. Finding them is the work, because a number doesn't tell you what divides it.

### Start with every number

The plain way is to ask. For a number `x`, test every number from 1 up to `x`, and add the ones that leave no remainder. Nothing is missed, because a factor is never larger than its number.

But most of those tests find nothing. For 100 numbers near 100,000, that is about 10 million tests. It fits the limits here, yet nearly all of the work is wasted.

### One test, two factors

Factors come in pairs. Since 2 divides 12, so does 12 ÷ 2 = 6, because 2 × 6 = 12. We call 6 the partner of 2. One test gives us both.

The picture below puts each factor of 12 over its partner. Watch what happens after 3.

<figure data-figure="partners"></figure>

So we only need the smaller number of each pair. We test `d` = 1, 2, 3 and on, and stop once `d × d` is past `x`. When `d` is a factor, we add it and its partner.

The picture below runs this on all three numbers of the first example. Watch how much of the rows of 12 and 7 is crossed out.

<figure data-figure="pair-walk"></figure>

The row of 12 needs three tests, not twelve. Testing small numbers in turn like this is called trial division, and here it stops at the square root of `x`.

### Why nothing is missed

Suppose both numbers of a pair were above the square root of `x`. Their product would then be more than `x`, so they would not be a pair. So every pair has a number at or below the square root, and the loop tests all of those. The larger number comes in as its partner.

Nothing is added twice either, as long as we watch one case. When `d × d` equals `x`, `d` is its own partner. That is one factor, so add it once. This happens for 1, 4, 9 and every other perfect square.

The picture below leaves that check out. The sums for 2 and 3 still come out right, so the mistake is easy to overlook.

<figure data-figure="added-twice"></figure>

The same case is why the loop must still run when `d × d` equals `x`. Stop one test early, and 4 loses its factor 2.

### Cost

Call the list length N and the largest number X. Each number takes at most √X tests, so the time is O(N × √X). For 100,000 that is 316 tests for each number. The full list takes about 31,600 tests, down from 10 million.

Besides the list we return, we keep only a few numbers, so the extra space is O(1).
