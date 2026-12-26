## Count each value

One value fills half the array, but its copies can sit anywhere. Two of them may be side by side, or none may be.

The simplest way is to count. Take each value in turn, and read the whole array to see how many times it appears. Every value but one appears once, so the first count above 1 gives the answer.

The picture below walks the fourth example, `nums = [5, 1, 8, 2, 8, 8]`. In the grid, a row is the value being counted and a column is a value read for that count. Each step fills one whole row.

<figure data-figure="count-each"></figure>

It is correct, because each count covers the whole array. But every count costs a full read, even for a value that turns out to appear once. With 10,000 positions, the other 5,000 values may all come first. That is about 50 million reads. So this is O(n²) time and O(1) space.

## Remember what has been seen

We don't need the full count. Every value except the answer appears once. So the first value we meet a second time must be the answer.

To notice that, remember the values already passed. A set answers "did this value come by earlier?" in one lookup, on average, however much it holds. Walk the array once. For each value:

1. If it is in the set, return it.
2. If not, add it to the set and move on.

The picture below runs this on the same array. Watch the grid: one lookup that finds nothing crosses out a whole row, every pair of this value with an earlier one. Then watch the second 8. It finds the first 8 in the set, and the walk stops before the third.

<figure data-figure="first-repeat"></figure>

A set that finds a value by its hash, a number worked out from the value, is called a hash set.

### Why the first repeat is right

A value that appears once is never in the set when we reach it. So a wrong value is never returned. The answer appears at least twice, because `n` is at least 2. So its second copy always finds the first.

The order matters: look up first, then add. A value added before it asks finds itself. On the fourth example that mistake returns 5, the very first value.

Comparing nearby positions instead is easy to get wrong. The copies in `[7, 4, 7, 9, 7, 2, 7, 6]` are never side by side. In `[7, 1, 2, 7]` they are three places apart, so a check that looks two places ahead misses them.

### Cost

Each value is looked up once and added at most once, so this is O(n) time on average. The set may hold all `n` other values before the answer repeats, so it is O(n) space.
