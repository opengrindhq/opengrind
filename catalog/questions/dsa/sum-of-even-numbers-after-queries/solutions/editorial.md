## Rescan array after each query

Each query changes one number, but the answer is about the whole list. The direct way is to do exactly what is asked. Apply the query, then read every number and add up the even ones.

The change stays in the list, so the next query starts from the new numbers.

The picture below runs this on the fourth example. The grid on the right shows every number read, one row for each query. Watch how much of each row is grey: those numbers did not change.

<figure data-figure="rescan"></figure>

This is correct, because every sum is worked out from the current list. But with `n` numbers and `q` queries it reads `n × q` numbers. At 10,000 of each, that is 100 million reads. The time is O(n × q), which is too slow here. Beyond the answer list, it uses O(1) space.

## Maintain running sum of even values

A query leaves every number but one alone. So the part of the sum that comes from the others is still right. Keep the sum from one query to the next, and fix it for the one number that changed.

Add up the even numbers once, before the first query. Then each query takes three small steps:

1. Look at the old value. If it is even, it is in the sum, so subtract it.
2. Add `val` to it and store the new value in the list.
3. Look at the new value. If it is even, add it to the sum.

The picture below runs this on the same example. Each step fills one cell of the grid and crosses out the reads we no longer need. The bottom row shows the sum being fixed. An odd value is crossed out there, because it is never part of the sum.

<figure data-figure="kept-sum"></figure>

The four queries meet the four cases there are: odd to even, even to even, even to odd, and odd to odd. The same two checks cover all of them. This is often called keeping a running sum.

### Why it stays right

Before each query, the sum counts exactly the even numbers in the list. Taking out the old value, if it was even, leaves the sum of the other even numbers. Putting in the new value, if it is even, makes the sum right for the new list. So it is right after every query.

The order matters only in one way: read the old value before you overwrite it.

Two near misses fail on lists of one number:

- **Adding the new value without taking out the old one.** With `nums = [2]` and the query `[2, 0]`, the 2 becomes 4. The sum should be 4, but this gives 2 + 4 = 6.
- **Changing the sum only when `val` is even.** With `nums = [3]` and the query `[1, 0]`, the 3 becomes 4. An odd `val` turned an odd number even, so the sum should be 4, not 0.

Negative numbers need care too. In C++, Java and JavaScript, `-3 % 2` is `-1`, not `1`. So test for even with `x % 2 == 0`, which works for every integer.

### Cost

The first sum reads all `n` numbers once. After that, each of the `q` queries does a fixed amount of work. The time is O(n + q). Beyond the answer list, only the sum and a few single values are kept, so the extra space is O(1).
