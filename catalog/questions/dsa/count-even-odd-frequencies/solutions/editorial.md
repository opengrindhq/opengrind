## Count each value by scanning

The question has two kinds of odd in it, and it is easy to mix them up. The value 7 is an odd number. But if 7 appears twice, it appears an even number of times. Only the second fact counts.

So for each different value we need its tally, the number of times it appears. The simplest way is to take one value and read the whole list, counting the matches. If the tally is odd, add one to `odd`. Otherwise add one to `even`.

Each value must count once. So remember the values already seen, and skip them when they come back.

The picture below runs this on the second example, `arr = [7, 3, 7, 3, 3, 8]`. Watch the grid: every new value fills a whole row.

<figure data-figure="scan-each"></figure>

It is correct, but slow. When all `n` numbers are different, it makes `n` scans of `n` numbers. For 5,000 numbers that is 25 million reads. The time is O(n²), and the seen values take O(n) space.

## Read the list once, then check each tally

Each scan reads the whole list and keeps only the matches for one value. But every number we read belongs to some value's tally. If each number adds one to its own tally, a single pass gives all the tallies.

We need to find a value's tally straight away. A hash map does that: it stores a tally under each value, and reaches it in constant time on average.

In the picture below, a tally is a row of boxes that pair up. Watch the row for 3 change from odd to even and back.

<figure data-figure="tally-once"></figure>

That row shows why we wait. A tally can change with any number, so it is safe to judge only when the list ends.

Now check each finished tally once. Dividing by 2 pairs the boxes up. A remainder of 1 means one box has no partner, so the tally is odd.

<figure data-figure="check-tallies"></figure>

### Why it's correct

Every number adds one to exactly one tally, so each tally is right at the end. Each different value has one tally, so it is counted once. A tally is either odd or even, never both. So the even answer is the number of tallies minus the odd answer.

An empty list has no tallies, and the same code returns `[0, 0]`.

### Two traps

It is tempting to say that a value seen once is odd and any repeat is even. The next picture runs that rule on the same list.

<figure data-figure="wrong-repeat"></figure>

It fails on `arr = [4, 4, 4]` too: it returns `[0, 1]`, and the answer is `[1, 0]`.

The other trap is adding up the tallies instead of counting them. On `arr = [5, 5, 5, 6, 6, 7]` that returns `[4, 2]`. The answer is `[2, 1]`. The two answers must add up to the number of different values, 3 here, not to the length of the list.

### Cost

The pass makes one update for each number, and the check looks at each tally once. That is O(n) time on average, instead of O(n²). The map holds one tally for each different value, so it takes O(n) space.

A plain array indexed by value would need a billion places, because values go up to 10^9. The map stores only the values that appear.
