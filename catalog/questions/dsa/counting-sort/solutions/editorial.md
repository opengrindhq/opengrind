## Count each value, then write them out

You can't place a value until you know how many smaller ones there are. A comparison sort finds that out by comparing elements, about n log n times. Without comparing them, how do you know where 2 belongs?

The range answers that. We already know that -3 comes before -2, and -2 before -1. Only one thing is missing: how many copies of each value the list has.

So give every possible value its own counter, and put the counters in order. A value goes straight to its counter, whatever the other elements are.

One detail is left. A list index can't be negative, but a value can. Find the smallest value `lo` and the largest `hi`. Then subtract `lo` from every value: the value `x` uses slot `x - lo`. The smallest value lands in slot 0 and the largest in slot `hi - lo`, so we need `hi - lo + 1` slots.

The picture below counts the first example, `[5, -3, 0, 5, 2]`. Watch slot 8, where both copies of 5 land.

<figure data-figure="count"></figure>

Now walk the slots from the first to the last. Slot `i` stands for the value `i + lo`. Write that value as many times as its counter says. The next picture continues the same example.

<figure data-figure="write"></figure>

Sorting by counting, with no comparisons to decide the order, is called counting sort.

### Why it is correct

Each slot stands for a value one larger than the slot before. So when we write a value, every smaller value is already out. Nothing is lost or added either: each element raised one counter by 1, and each counter writes exactly that many copies.

Three slips break it:

- Using the value itself as the index. Say you keep 10,001 counters, from 0 to 10000. On `[-1, -10, 2, -2]`, Python takes index -1 to mean the last counter, so -1 comes out as 10000. Java stops with an error.
- Writing each value once. On `[4, 4, 4, 4, 4]`, that returns a single 4.
- Making `hi - lo` slots. The largest value then has no slot, even on `[7]`.

### Cost

Let `n` be the length of the list and `k = hi - lo + 1` the number of slots. Finding `lo` and `hi` takes one pass, and counting takes another. The walk visits `k` slots and writes `n` values. That is O(n + k) time.

The counters take O(k) space, and the output takes O(n).

Here `k` is at most 20,001, so this is fast. The cost follows the range, though, not only the length. A list with just -10000 and 10000 still needs 20,001 slots. If five values were spread over a billion, a comparison sort would be the better choice.
