## Count the smaller distinct values

For each number, count how many distinct values are smaller than it. Add one, and that is its rank. Equal numbers have the same count, so they share a rank, and the ranks never skip. Building a set of smaller values for every element takes O(n²) time and O(n) space. That is fine for small lists but too slow for 100,000 numbers.

## Sort the distinct values and number them

Sort the distinct values from smallest to largest, and give each one the next number as its rank. Store those ranks in a lookup table. Then replace each element with the rank stored for its value. Sorting takes O(n log n) time, and the lookup table takes O(n) space. This is the one to use.

On the first example, `arr = [15, 3, 9, 3]`:

| Distinct value (sorted) | Rank |
|---|---|
| 3 | 1 |
| 9 | 2 |
| 15 | 3 |

Replacing each element gives `[3, 1, 2, 1]`.
