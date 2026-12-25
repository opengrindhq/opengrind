## Sort by position in arr2

An ordinary sort puts small numbers first. Here `arr2` makes its own order, and the numbers it leaves out follow a different rule.

One sort can handle both if we give it something better to compare. Give each number a rank: its position in `arr2`. A number that isn't in `arr2` gets `len(arr2)`, one more than the highest position. Then sort by rank, and settle ties by value.

The picture below ranks the first example. The numbers of `arr2` keep one colour each. At the last step, look at where the plain numbers land.

<figure data-figure="rank"></figure>

It is correct because the ranks put `arr2` in its own order and everything else behind it. Copies share a rank, so they stay together. The leftover numbers all share the last rank, so there the value decides.

The tie rule is easy to forget. Without it, leftover numbers come out in input order. On `arr1 = [9, 1, 5]` and `arr2 = [5]` that gives `[5, 9, 1]`, but the answer is `[5, 1, 9]`.

Sorting takes O(n log n) time, where `n` is the length of `arr1`. The ranks take O(n) space. For 1000 numbers that is fast enough, and it is a sound answer in an interview.

## Count and write out

The sort compares numbers to find an order. But we already know the order: `arr2` first, then the values going up. All we don't know is how many copies of each value to write.

Values never go past 1000. So keep one counter for each value from 0 to the largest in `arr1`. Read `arr1` once to fill them.

<figure data-figure="tally"></figure>

Now walk along `arr2`. For each number, write as many copies as its counter says, then set the counter back to 0.

<figure data-figure="write-order"></figure>

The counters that still hold something belong to the leftover numbers. They already stand from smallest to largest. **Walking the counters from 0 up writes the leftovers in order, without sorting them.** This is called counting sort.

The picture below makes that last walk. Watch what it does at a grey counter, and why the counter is empty.

<figure data-figure="write-rest"></figure>

### Why it is correct

Each number of `arr1` raised one counter by one, and each counter is written out once. So every number appears in the answer exactly as often as in `arr1`. The two walks give the two parts of the order.

Three slips break it:

- **Writing a number of `arr2` once.** On `arr1 = [2, 2, 1, 2]` and `arr2 = [2, 1]` that returns `[2, 1]`. The answer is `[2, 2, 2, 1]`.
- **Not clearing the counter.** The last walk then writes the numbers of `arr2` a second time. Even `arr1 = [0]` and `arr2 = [0]` returns `[0, 0]`.
- **Stopping one value short.** On `arr1 = [1000, 3, 1000, 1]` and `arr2 = [3]` both copies of 1000 are lost. The values 0 to 1000 need 1001 counters.

### Cost

Filling the counters takes `n` steps, writing takes `n`, and the last walk visits at most 1001 counters. The range is fixed, so this is O(n) time.

There are never more than 1001 counters, however long the list is, so they take O(1) space besides the answer.

This works because the range is small. If values could be any 32-bit integer, sort by rank instead.
