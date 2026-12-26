## Count each value

The mean, the median and the mode are three small jobs. Each has a rule that is easy to miss, and only the mode can be slow.

**The mean** is the sum over `N`, in lowest terms. Take `[7, 3, 9, 3, 7, 1]`, where the sum is 30 and there are 6 values. The picture below divides 30 and 6 by different numbers.

<figure data-figure="reduce"></figure>

Only the largest number that goes into both finishes the job in one division. It is called the greatest common divisor, or gcd. A sum of zero needs no special case: the gcd of 0 and `N` is `N`, which gives `0/1`.

**The median** needs the values in order, so sort a copy. The picture below finds the middle of the same list.

<figure data-figure="middle"></figure>

When `N` is odd, there is one middle value, and the median is that value over 1. When `N` is even, taking only the lower middle value is wrong. For `[1, 2]` it gives `1/1`, but the median is `3/2`.

**The mode** needs a count for each value. The simplest way is to read the whole list once for each different value. The picture below does that.

<figure data-figure="every-pass"></figure>

It is correct, but it repeats the same reading. With 100,000 values and 10,001 different ones, that is about a billion reads. For k different values the time is O(n × k), which is O(n²) when all of them differ. The sorted copy takes O(n) space.

## Sort and scan

We already have a sorted copy for the median, and the slow part never used it. In that copy, equal values stand side by side. So the count of a value is the length of its run, and one walk measures every run.

In the picture below, watch the two runs of length 2.

<figure data-figure="runs"></figure>

The mean and the median are found as before. The answer for this list is `[5, 1, 5, 1, 3]`.

### Why it's correct

Sorting leaves no copy of a value outside its run, so each length is a full count. The best changes only when a run is **longer**. On a tie, the run we met first stays, and in sorted order it has the smaller value. Writing `>=` would return 7 here instead of 3.

The order matters. The picture below counts correctly, but settles the tie by the order of the given list.

<figure data-figure="first-seen"></figure>

### Cost

Sorting takes O(n log n) time. The walk takes O(n), because each box belongs to one run. Finding a gcd takes only a few steps. The sorted copy takes O(n) space.

A hash map, which stores a count under each value, would also count in one pass. We would then have to compare tied values ourselves. The map would also leave the median to find. Because no value is above 10,000, one count for each possible value can give both without a sort. Its time grows with `N` plus 10,001.
