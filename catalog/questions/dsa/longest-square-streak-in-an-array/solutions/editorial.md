## Try every group of values

A streak can use values from anywhere in the list, in any order. So you can't tell from a value's position whether it belongs.

The direct way is to try every group of two or more values. Sort the group, then compare each value with the square of the one before it. The picture below does this for the first example, `nums = [5, 25, 125]`. Watch the bottom row: it shows what each value has to be.

<figure data-figure="every-group"></figure>

No group is skipped, so the answer is right. But a list of `n` values has about 2ⁿ groups, and sorting one costs up to O(n log n). The total is O(2ⁿ · n log n) time, with O(n) space for the group.

## Search the list for each square

Most of those groups never had a chance. Once you pick the smallest value of a streak, the rest is fixed. After 6 comes 36, and after 36 comes 1296. There is nothing to choose.

So take each value as a start and look for its square in the list. If it is there, look for the square of that, and so on. The picture below runs this on the second example, `nums = [6, 36, 7, 49, 1296]`. Watch the red lists: every value was read, and nothing was found.

<figure data-figure="scan-list"></figure>

Each start may read the whole list, so this is O(n²) time in the worst case. It needs O(1) space. On 100,000 copies of 2, every start scans the full list for a 4 that isn't there. That is 10 billion reads.

## Set of values and square walk

The scan asks one question: "is this value in the list?" It never uses the position. A hash set answers that question in one lookup, on average, so put every value in a set first.

Then walk as before. From each start, keep squaring while the square is in the set, and count the values. The picture below runs it on the same example. Each step squares one value and draws an arrow to the result, so a double arrow is a square worked out twice. The set hands out its values in an order of its own, and that is fine, since every value gets its turn.

<figure data-figure="square-links"></figure>

### Why the walks stay short

The walk from 6 passes through 36, and 36 is also a start. Repeated work like that is often a warning of O(n²) time. Here it is harmless, because squares grow so fast.

The next picture walks the longest streak the limits allow, on `nums = [256, 2, 65536, 4, 2, 16]`. The set keeps the repeated 2 once. Look at the row that starts at 2: even that walk ends after five values.

<figure data-figure="longest-walk"></figure>

### Why nothing is missed

The longest streak has a smallest value, and that value is one of the starts. From there each next value is forced, so the walk follows the whole streak.

Starting only from the smallest value of the list is a near miss. On `[81, 3, 2, 9]` the smallest value is 2, and its square is not there. The answer is 3, from the streak 3, 9, 81. The test `smallest-start-trap` catches this.

Two details are easy to get wrong:

- Count values, not squarings. The streak 2, 4 has two values but one squaring.
- A square can reach 10¹⁰, which overflows a 32-bit integer. Compute it in 64 bits, and stop once it passes 100,000.

### Cost

Building the set takes O(n) time. Each start makes at most four lookups, because no walk has more than five values. So the total is O(n) time on average, and O(n) space for the set.
