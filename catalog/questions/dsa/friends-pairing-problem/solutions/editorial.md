## Recurse on the last friend

Four friends can be split in 10 ways, and you could write them all out. Twenty friends have 23,758,664,096 ways. We need to count them without listing them.

Look at one friend only, the last one. That friend is either single or in a pair. The picture below takes every way for four friends, A to D, and sorts them by who D is with.

<figure data-figure="last-friend"></figure>

If friend `n` is single, the other `n - 1` friends are split among themselves. If friend `n` is in a pair, there are `n - 1` partners to choose from. Each choice leaves `n - 2` friends to split among themselves. So:

`ways(n) = ways(n - 1) + (n - 1) × ways(n - 2)`

Every way puts the last friend in exactly one of these cases, with one partner at most. So none is missed and none is counted twice.

A function can call itself once for each case and add what comes back. It stops at the smallest groups. One friend has one way, to stay single. No friends also have one way, which is to do nothing.

Step through the picture below. Each line says how many friends leave, and how many choices there are. The purple group is adding up its ways, and the blue group is what is left. Watch for the two orange boxes: the ways for 2 friends are worked out twice.

<figure data-figure="calls"></figure>

The answer is right, but the repeats grow fast. For 30 friends it already takes 2,692,537 calls. Each call makes up to two more, and the tree is `n` levels deep. That is O(2^n) time. The calls waiting on each other take O(n) space.

## Build upward keeping two values

Two friends can be split in the same number of ways every time we ask. So work out each count once, starting from the smallest group.

Each new count needs only the two before it. Keep `cur`, the newest count, and `prev`, the one before it. When friend `k` joins, there are `k - 1` partners to pick from, so the new count is `cur + (k - 1) × prev`. Then both names move up by one.

The picture below adds the same four friends this way. One step fills a box from the two before it, and the next moves both names up. Watch the two arrows: they are the two cases again. A crossed-out box is a count no later step reads.

<figure data-figure="two-counts"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. Here the whole list of counts shrinks to two numbers.

### Why it's correct

When the loop reaches friend `k`, both counts it reads are final. The two cases cover every way, so the new count is final too. That carries on up to `n`.

The near-miss is to add the two counts without the partners, as Fibonacci does. For 3 friends that gives 2 + 1 = 3. But friend 3 has two possible partners, so the answer is 2 + 2 × 1 = 4.

### Keep the numbers small

The count first passes `10^9 + 7` at 19 friends. Take the remainder at every step, not only at the end. Adding and multiplying remainders gives the same final remainder, so nothing is lost.

One product can still reach about `10^13`. That needs a 64-bit integer in C++ and Java. JavaScript's ordinary numbers hold it exactly.

### Cost

The loop does one multiplication, one addition and one remainder for each friend from 2 to `n`, so it takes O(n) time. It keeps two counts however many friends there are, so it uses O(1) space.
