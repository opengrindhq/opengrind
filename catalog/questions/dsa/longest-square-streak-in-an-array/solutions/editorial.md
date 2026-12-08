## Every group of values

A streak is a group of values, sorted, where each value is the square of the one before. Checking every group is correct, but a list of length n has 2ⁿ groups. Sorting each one adds more work. This is exponential, so it only works for very short lists.

## Search the list for each square

Since the order of the list does not matter, each streak is a chain of values: a, a², a⁴, and so on. Start from each value and look for its square anywhere in the list. Keep going while the square is found. This is correct. But every lookup scans the whole list, so in the worst case the work is O(n²) time.

## Set of values and square walk

Only which values are present matters. Put them in a set, so a lookup takes constant time.

From each value, square it while the square is in the set, counting how many values the chain has. Keep the best count of two or more. The chain can only square a few times before it passes 10⁵: from 2 the chain is 2, 4, 16, 256, 65536, which is five values. So each start does at most a handful of lookups.

Walkthrough on `[6, 36, 7, 49, 1296]`. The set holds 6, 36, 7, 49 and 1296.

- Start at 6. Its square 36 is present, so the count goes to 2. Then 36 squared is 1296, present, so the count goes to 3. Then 1296 squared is above 10⁵, so the walk stops. Count 3.
- Start at 7. Its square 49 is present, count 2. Then 2401 is not present. Count 2.
- The walk from 36 gives 2 (36 and 1296). The walks from 49 and 1296 give 1, which is not a streak.

The best is 3. The walk costs a few lookups for each of the n values, so the time is O(n) and the space is O(n) for the set.
