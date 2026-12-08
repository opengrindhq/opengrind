## Remove one element at a time

Count how many copies each value has. Then do the `k` removals one at a time. Each time, take one copy from the value that has the fewest copies left. When a value's last copy goes, it no longer counts. At the end, count the values still present.

This is correct, because the cheapest value is always the best one to clear next. But each removal scans every value to find the fewest copies, so the cost is O(k × d), where d is the number of distinct values. It uses O(d) space. With 100,000 elements and many distinct values, that is far too slow.

## Clear the smallest groups first

Clearing a value costs exactly its number of copies, and it removes that value from the count. So the cheapest values to clear are the ones with the fewest copies.

Count the copies of each value and sort those counts from smallest to largest. Walk the list in order. While the removals left cover the next count, clear that value and spend its count. Stop at the first value you cannot clear, because every value after it has at least as many copies. The answer is the number of values that were not cleared.

This takes O(n) to count and O(d log d) to sort, so O(n + d log d) time and O(d) space.

On the first example, `arr = [6, 6, 2, 8, 2]` and `k = 2`:

- Copies: 6 has 2, 2 has 2, 8 has 1. Sorted counts: 1, 2, 2.
- The value 8 costs 1. Clear it. One removal is left, and 6 and 2 remain.
- The next count is 2, which costs more than the one removal left. Stop.
- Answer: 2.
