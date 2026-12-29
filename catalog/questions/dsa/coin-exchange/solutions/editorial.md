## Try both choices at every coin

One exchange is easy to judge: add three numbers and compare. The hard part is that the new coins can be exchanged too.

Take a coin of 24. It exchanges for 12, 8 and 6, which add up to 26. But 12 exchanges for 6, 4 and 3, which add up to 13. So the best total is 13 + 8 + 6 = 27.

What counts is the most each smaller coin can bring, not the number on it. So ask the same question of each smaller coin first. Add their three answers, compare the sum with keeping the coin, and take the larger.

This is recursion, and it stops at 0 and 1. Exchanging either gives only zeros, so we keep them.

The picture below settles a coin of 12. Each line names the division that made the smaller coin. Each step settles one coin from the totals of its three smaller coins. Watch for the orange coins: they were settled before, and are worked out again from scratch.

<figure data-figure="every-exchange"></figure>

It is correct, because every coin compares its only two choices. The three smaller coins don't affect each other, so the best sum is the sum of their best totals.

The repeats make it slow. The number of calls grows a little faster than the coin itself, about O(V^1.09) for a coin worth `V`. A coin of a billion makes about 7 billion calls. Each division at least halves the coin, so the calls go O(log V) deep, and that is the space.

## Memoized recursion

The orange coins point to the fix. The most a coin can bring depends only on its value, not on how we got it. So work out each value once, write the answer down, and read it when the value comes up again. This is called memoization.

It helps because so few values ever come up. Halving and then taking a third gives the same coin as taking a third and then halving. Every value is the first coin divided by some 2s and some 3s, rounded down.

The picture below starts from 24, and only nine values can come up. Each step fills one box, with arrows from the three smaller coins it reads. Watch box 12. It says 13, so the 24 counts its half as 13, not 12.

<figure data-figure="boxes"></figure>

### Why it's correct

A box is filled only after the three boxes it reads. Each box holds the larger of the two choices, just as before. Reading an answer again can't change it, so the result is the same as trying everything.

Adding the face values of one exchange is the near miss. On a coin of 24 it returns 26, and the answer is 27.

Keep the total in a 64-bit integer. A coin of a billion can bring 4,243,218,150, which doesn't fit in a signed 32-bit integer.

### Cost

A coin worth `V` can be halved about log V times and divided by 3 at most that often. So at most O(log² V) different values come up. For a billion there are 242 of them, counting 0.

Each value takes one addition and one comparison, so the time is O(log² V). There is one box for each value, so the space is O(log² V) too.

Use a hash map for the boxes, not an array with a place for every value up to `coin`. The array would need a billion places, and nearly all would stay empty.
