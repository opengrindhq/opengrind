## Count every covered position

One order of the numbers has to serve every request at once. Trying every order is hopeless: 10 numbers already have over 3 million orders.

So look at one position instead. Its number is added once for every request that covers it. If three requests cover a position, its number counts three times. Nothing else about the requests matters, so first count how many cover each position.

The picture below does that on the second example, with `requests = [[1, 2], [2, 3], [2, 2]]`. Each step takes one request.

<figure data-figure="count-each"></figure>

The counts are 0, 1, 3 and 1. Now the numbers 2, 9, 5 and 3 need places. The next picture puts two of them on two positions, both ways.

<figure data-figure="trade"></figure>

The bigger number should be added more times. So put the numbers in order, largest first, and do the same with the counts. Then pair them up. The picture below writes each number as often as it is added.

<figure data-figure="pair-up"></figure>

Taking the best pair at each step is a greedy method. The answer is 35.

### Why no other order is better

Take any order where a bigger number sits on a smaller count than a smaller number does. Let those two trade places. The total goes up, as in the picture. Keep trading until no such pair is left. What remains is largest with largest. Equal numbers or equal counts can go either way, with the same total.

Both lists must be in order. Sorting only the numbers fails on `nums = [10, 20, 30]` with `requests = [[2, 2], [1, 2], [2, 2]]`. There 30 lands on position 0, which no request covers, and the total is 50 instead of 110.

### Cost

With `n` numbers and `r` requests, the counting can take `n × r` writes. With 100,000 of each, and every request covering the whole list, that is 10 billion. Sorting adds O(n log n), so the time is O(n × r + n log n). The counts and the sorted numbers take O(n) space.

## Count coverage from starts and stops, then pair

The pairing is fast. The counting is the slow part, because a long request writes the same +1 over and over.

From one position to the next, a request changes the count in only two places. It adds 1 where it starts. It takes 1 away just past its end. So we keep a list of changes, and each request makes two writes, however long it is. The picture below does this on the same example. The extra box is for requests that cover the last position.

<figure data-figure="two-writes"></figure>

To get the counts back, walk from left to right and add up the changes. In the picture below, compare each count with the blue cells above it.

<figure data-figure="add-up"></figure>

These are the same counts as before: 0, 1, 3 and 1. From here the code is the same: sort, pair and add, which gives 35 again. The list of changes is called a difference array. Adding it up from left to right is taking its prefix sums.

### Why the counts are right

At any position, the running count holds +1 for each request that has started. It holds −1 for each one that ended earlier. What is left is the requests that cover this position.

The −1 goes one past the end, because the last position is still covered. Writing it at the last position breaks the smallest case: one number, 5, and one request from 0 to 0. The +1 and −1 land in the same box, and the answer comes out as 0.

### Keeping the total small

The true total can reach 10^15, and one product can reach 10^10. That is too big for a 32-bit integer, so multiply in 64 bits. Take the remainder after each addition. It changes only what we store, never which pairs we choose.

### Cost

The requests take O(r) time, the walk O(n), and sorting O(n log n). Together that is O(n log n + r). The changes, counts and sorted numbers take O(n) space.
