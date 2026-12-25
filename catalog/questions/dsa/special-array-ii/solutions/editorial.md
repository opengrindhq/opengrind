## Check every pair in every range

Testing one pair is easy: is one number even and the other odd? Call a neighbouring pair **bad** when both are even or both are odd. A range is special when it holds no bad pair. The hard part is that thousands of queries can ask about the same pairs.

The simplest way takes each query on its own. Go through the pairs inside its range, and answer false if any is bad.

The picture below runs this on `nums = [1, 2, 3, 5, 6]` with three queries. Each line of the grid is one query, and each column is one pair. Watch for a column marked twice: that pair was tested twice.

<figure data-figure="every-pair"></figure>

It is correct, because every pair in the range is tested. It is slow, because nothing is remembered between queries. With 100,000 queries that each cover 100,000 numbers, that is about 10 billion tests. The time is O(n · q), for `n` numbers and `q` queries. Beyond the answers, it needs O(1) space.

## Running count of bad neighbour pairs

A pair is bad because of its own two numbers. The query has no say in it. So we can test each pair once and keep what we learn.

A list of good and bad pairs would still have to be searched for every query. Keep a running count instead: `bad_so_far[i]` is how many bad pairs end at index `i` or before it.

The picture below fills it in one pass. A bad pair adds 1, and any other pair adds 0.

<figure data-figure="build"></figure>

Now take a query `[left, right]`. Its pairs are the ones that end after `left`, up to `right`. The count at `right` holds all of those, and also every earlier bad pair. The count at `left` holds exactly the earlier ones. So `bad_so_far[right] - bad_so_far[left]` is the number of bad pairs inside the range. The range is special when that is 0.

The next picture answers the three queries this way. In the last one, watch the bad pair sit across the left end of the range.

<figure data-figure="subtract"></figure>

Stored totals like these are called prefix sums, because each one adds up a prefix, the front part of the list.

### Why it's correct

The bad pairs that end by `right` split into two groups. One group ends by `left`, and the other ends after it. A pair in the first group starts before `left`, so it is not inside the range. A pair in the second group starts at `left` or later, so it is. Taking the first group away leaves exactly the bad pairs inside.

A range of one number reads the same count twice. The difference is 0, so the answer is true.

### The trap: which count to take away

With sums of numbers, we take away the total before `left`, because the number at `left` is in the range. Here we count pairs, and the pair ending at `left` is not in the range. The picture below makes that mistake on the same example. The last answer comes out false, but it should be true.

<figure data-figure="one-too-early"></figure>

### Cost

Each pair is tested once, and each query is two reads and one subtraction. That is O(n + q) time. The counts take O(n) space.
