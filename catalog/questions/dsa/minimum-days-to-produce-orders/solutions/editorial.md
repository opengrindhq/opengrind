## Check each day in turn

The machines finish their items on different days, so no single division gives the answer. But name a day, and counting is easy. A 3-day machine has finished `7 / 3`, rounded down, or 2 items by day 7.

So try day 1, then day 2, and stop at the first day whose total reaches the order. The picture below does this for three machines and an order of 5. Watch day 6, where two machines finish an item at once.

<figure data-figure="each-day"></figure>

This is correct, because every earlier day was tried and had too few. But the answer can be close to a million billion days (10^15). Each day tried divides once for all n machines. That is O(answer × n) time, which is far too slow. One running total is enough, so the space is O(1). The Python code keeps each machine's count for the picture, which takes O(n).

## Binary search on the number of days

A finished item stays finished. So the total never drops from one day to the next.

The picture below shows the total for every day of the same example. Watch where the columns first reach the top of the orange band, which is the order.

<figure data-figure="two-sides"></figure>

The days split once, into too early and enough, and we want the first day that is enough. Counting one day in the middle tells us which side it is on. That settles every day on one side of it.

Keep two days, `lo` and `hi`, with the answer always between them. `lo` starts at 1. `hi` starts at `min(times) × orders`, the day the fastest machine alone would fill the order. The other machines can only help, so the answer is no later.

Now count the items made by the middle day, `mid`:

- If they reach the order, every later day is enough too, so none of those is the first. Move `hi` onto `mid`.
- If they don't, every earlier day is too early as well. Move `lo` to `mid + 1`.

The picture below runs this until `lo` and `hi` meet. Watch how much one count crosses out. Once the machines counted have filled the order, the count stops, and the rest are left out.

<figure data-figure="halve-days"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A day is crossed out for one of two reasons. Either it is too early, or a smaller day is also enough. The first day that is enough is neither, so it always stays. `mid` is always below `hi`, so every count shrinks the range until one day is left.

### Traps

The order can be filled exactly. In `exact-hit-trap`, machines of 4 and 6 days must make 5 items. By day 12 they have made 3 + 2 = 5. A version that waits for more than 5 returns 16.

A day that is enough may be the answer, so `hi` must not move below it. On the same test, `hi = mid - 1` steps past day 12 and returns 11.

Adding up the machines' speeds counts parts of items. In the example above, the three make 13/12 of an item a day between them. That suggests 5 days, but by day 5 only 4 items are finished.

### Cost

Each count reads at most all n machines, and each count halves the range. The range holds at most 10^15 days, so about 50 counts are enough. That is O(n log(min(times) × orders)) time. Only a few numbers are kept, so space is O(1).

Days can pass what 32 bits hold. Use 64-bit integers in C++ and Java, and convert before multiplying `min(times)` by `orders`.
