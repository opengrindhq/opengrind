## Check the parity of n

The answer must be a multiple of 2 and a multiple of `n` at the same time. It is easy to find a number that is both, because `2 * n` always is. The hard part is being sure that no smaller number works.

### The brute force

Try 1, 2, 3 and so on. Stop at the first number that both 2 and `n` divide with nothing left over. This is correct, because it looks at every number in order.

It is also slow for such a small question. The answer can be as large as `2 * n`, so it may test `2 * n` numbers. That is O(n) time. Most of those tests are wasted: a number that is not a multiple of `n` never had a chance.

### Only two numbers can win

So look only at the multiples of `n`: first `n`, then `2 * n`. One of these two is always the answer, and one check says which.

The check is the parity of `n`, which means whether `n` is even or odd. The remainder `n % 2` tells us: 0 for even, 1 for odd.

The picture below lays blocks of length 3 and blocks of length 2 along a ruler. A row of blocks can only end on a multiple of its block's length. Watch for the first number where both rows end.

<figure data-figure="odd"></figure>

When `n` is even, the first block is already enough. The next picture shows that, and then what goes wrong if we double anyway.

<figure data-figure="even"></figure>

### Why it is correct

The smallest multiple of `n` is `n` itself, so nothing below `n` can be the answer. If `n` is even, it is a multiple of 2 too, and we return it.

If `n` is odd, it is not a multiple of 2. The next multiple of `n` is `2 * n`, and no multiple of `n` lies between them. Two times any integer is even, so `2 * n` always works.

The smallest input follows the same rule. For `n = 1`, 1 is odd, so the answer is 2.

This number has a name: the least common multiple of 2 and `n`. For two numbers in general you need more work to find it. Here one of the numbers is 2, so one check is enough.

### The traps

**Always doubling.** `2 * n` is a multiple of both, so it looks right. But for `n = 4` it returns 8, and the answer is 4. The test `four` catches it.

**Always returning n.** This is right only when `n` is even. For `n = 7` it returns 7, which is odd, and the answer is 14. The test `seven` catches it.

### Cost

The code does one remainder and at most one multiplication, whatever `n` is. That is O(1) time, down from O(n) for the brute force. It keeps nothing but `n`, so the space is O(1).
