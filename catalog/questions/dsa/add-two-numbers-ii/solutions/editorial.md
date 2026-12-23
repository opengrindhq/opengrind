## Stack the digits, then add from the ones place

Adding on paper starts at the ones digit. Here the ones digit is the last node of each list, and a list's links only lead forward.

Turning each list into an integer looks like a way round it. But a list may have 100 digits, and a 64-bit integer stops at about 19. Most languages would overflow. So we add digit by digit.

We can't start from the front either. A digit of the sum depends on the carry from its right, and that carry isn't known yet. The lists may also differ in length, so their first digits may belong to different places.

So we need the digits in the opposite order. Going back to each list's end for every digit would work, but it reads the same nodes again and again.

A stack does it in one walk. It gives back the newest item first. Push every digit as you pass it, and the last one, the ones digit, ends up on top. The picture below does this for 9742.

<figure data-figure="turn-round"></figure>

Give each list its own stack. Now one pop from each gives the two ones digits, the next pop the two tens digits, and so on. The columns line up by themselves, even when one number is longer.

At each step, add up to three things into `total`: a digit from each stack that still has one, and the `carry`. The ones digit of `total` is the next digit of the answer. Its tens digit is the new `carry`.

The answer's digits also come out ones first, but it must read the other way. So each new node goes in front of `head`, the first node of the answer so far. That turns the order back again.

The picture below adds 9742 and 586. Watch the last two steps: first one stack is empty, then both are, and only a carry is left.

<figure data-figure="columns"></figure>

### Why it is right

Each step adds the digits of one place, with the carry from the place to its right. The digit it writes is final, because nothing further left can change it. The ten left over moves left as 1, where it is worth the same.

The carry is never more than 1. The largest total is 9 + 9 + 1 = 19.

### The traps

The loop must run while either stack has a digit, or `carry` is not zero. Leave out the carry, and `carry-chain` fails: 9999 plus 1 gives 0000 when the answer is 10000.

Numbers line up by their last digits, not their first. Line them up at the front, and `short-front-trap` fails: 12 plus 3 becomes 12 plus 30, which is 42.

Add each new node at the end of the answer, and it comes out backwards. On the first example, 199 would read 991.

### The cost

Say the lists have m and n nodes. Each digit is pushed once and popped once, and a last carry adds at most one more step. So the time is O(m + n).

The two stacks hold m + n digits, which is O(m + n) space. The answer has at most max(m, n) + 1 nodes.
