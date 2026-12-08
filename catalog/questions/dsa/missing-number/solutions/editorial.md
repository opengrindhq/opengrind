## Sort, then scan for the first gap

Sort the numbers. If the list is complete from 0 to n - 1, each value matches its index. The first position where they differ is the missing value. If every position matches, the missing value is n.

Sorting takes O(n log n) time. The scan is O(n). Space is O(1) if the sort is in place.

## Look each value up in a set

Put the numbers in a set, then test 0, 1, 2 and so on up to n. The first value not in the set is the answer. Building the set is O(n) time and O(n) space.

## Exclusive-or everything together

Start with n. Then exclusive-or it with every index and every value. Every number from 0 to n shows up once among the start value and the indices (n is the start, 0 to n - 1 are the indices) and once among the values, except the missing one, which shows up only among the start and the indices. Equal numbers cancel to zero, so only the missing number is left.

On `[2, 0, 3]`, with n = 3:

| Step | Index | Value | Running result |
|---|---|---|---|
| start | | | 3 |
| 1 | 0 | 2 | 3 ^ 0 ^ 2 = 1 |
| 2 | 1 | 0 | 1 ^ 1 ^ 0 = 0 |
| 3 | 2 | 3 | 0 ^ 2 ^ 3 = 1 |

The answer is 1. This takes one pass, O(n) time, and one number of memory, O(1) space.

With n up to 10,000, even the sort is fast, so every approach here passes. The exclusive-or version is still the one to give in an interview, because it needs no extra memory.
