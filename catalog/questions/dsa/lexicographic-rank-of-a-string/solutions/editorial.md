## Count smaller letters after each position

Finding `s` in the sorted list is easy. Making the list is not: twelve letters have 479,001,600 rearrangements.

The simplest way is to build them all, sort them and look for `s`. That is correct, and fine for three or four letters. For twelve it is far too slow, and it does all that work for one position.

But we never need the list itself. The position of `s` is one more than the number of rearrangements before it, and those can be counted in whole blocks.

### How big is a block?

First we need to know how many ways some letters can be ordered. Any of them can go first, and the rest follow in any order. The picture below runs this for one, two and three letters.

<figure data-figure="ways-to-order"></figure>

So `k` letters have `k × (k - 1) × ... × 1` orders. This is called `k` factorial, written `k!`.

### Count the blocks before s

Take any rearrangement that comes before `s`. Read both from the left until they differ. At that place it has a smaller letter than `s`, and that is what puts it first.

So stand at each place of `s` in turn, and keep the letters before it as they are. Any smaller letter could go here instead, as long as it is still unused. The unused letters are exactly the ones after this place. Behind each choice, the letters left can stand in any order.

That gives one product for each place: the number of smaller letters after it, times the orders of the letters left. Add the products, then add 1 for `s` itself.

The picture below runs this on `bdac`. Watch the first step count six rearrangements at once, and the second step count four more.

<figure data-figure="count-before"></figure>

The sum is `1 × 6 + 2 × 2 + 0 + 0 = 10`, so `bdac` is at position 11. Writing a number as counts of factorials like this is called the factorial number system.

### Why it is correct

Every rearrangement before `s` first differs from it at exactly one place. So it is counted at that place and at no other. Nothing after `s` is counted, because it has a larger letter where it first differs.

The usual mistake is to count smaller letters in the whole string. The picture below runs that on `bca`. At `c` it counts `b` as well, but `b` is already in front.

<figure data-figure="used-letters"></figure>

It returns 5, and the answer is 4.

### Cost

For each of the `n` letters we look at every letter after it, so this is O(n²) time. For twelve letters that is 66 comparisons. The list of factorials takes O(n) space.
