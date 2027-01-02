## Try every split

A good cut for one piece can spoil the next one. So we can't pick the pieces one at a time and be sure.

Look at the end of the row instead. Some piece comes last. Suppose it starts after the first `cut` values. Then the total is the last piece's score, plus the best total for those first `cut` values.

That second part is the same question on a shorter row. So try every place the last piece can start, and ask the question again for what comes before it. Keeping the whole row as one piece is also a choice.

The picture below runs this on nine values. Each line in the tree carries the score of the last piece that was cut off. Watch for a question that comes up again.

<figure data-figure="every-split"></figure>

It is correct, because every split has a last piece, and we try them all. But the best total for the first 3 values was worked out twice. Each extra value makes the tree almost half as big again. Forty values already need more than 800,000 calls. The time is at most O(2ⁿ), and the space is O(n).

## Best total for each prefix

There are only `n + 1` different questions: the best total for the first 0, 1, 2, and so on up to `n` values. A run of values from the front of a list is called a prefix. So give each prefix a box, `dp[i]`, and answer each question once.

Box 0 holds 0. Every other box starts at -1, which means no valid split is known. Then take each start from left to right:

1. If its box is still -1, skip it. No valid split ends there.
2. Otherwise grow a piece from that start, one value at a time.
3. Once the piece holds three values, add its score to the start's box. Offer that sum to the box where the piece ends, which keeps the larger.

Working out the score looks slow, because it seems to need a sort each time. It doesn't. A piece that grows only gains values, so a value pushed out of the three smallest never comes back. Three numbers are enough: `first`, `second` and `third`. Each new value takes a few comparisons.

The picture below runs this on the first example. Watch the last box: it gets a total of 3 at first, then a better one.

<figure data-figure="fill-boxes"></figure>

Building answers from stored answers to smaller questions is called dynamic programming.

### Why nothing is missed

A piece always ends to the right of its start. So by the time we start from a box, every piece that could end there has already made its offer, and the box is final. Every valid split has a last piece, and that piece makes its offer too.

Skipping the -1 boxes matters. On `[1, 5, 2, 8, 3]`, starting from box 2 would leave two values in no valid piece. It offers -1 + 8 = 7, but the answer is 3.

### Cost

For each of `n` starts, the piece grows through at most `n` values, with constant work for each. That is O(n²) time, about half a million steps for 1,000 values. The boxes take O(n) space. A total can pass 300 billion, so use a 64-bit integer in C++ and Java.

### Going faster

No piece ever needs six or more values. Cut such a piece after its third value, and both parts are valid. The third-smallest value of a part is never lower than that of the whole piece. The other part adds zero or more, so the total doesn't drop. Trying only pieces of 3, 4 and 5 values gives the same answer in O(n) time. To do that, stop growing a piece once it holds five values.
