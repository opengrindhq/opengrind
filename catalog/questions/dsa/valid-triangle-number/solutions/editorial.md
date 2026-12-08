## Check every triple

Try every set of three positions. Sort the three lengths, then check whether the two shorter ones add up to more than the longest. This is correct and simple, but 1000 lengths make about 166 million sets. Time O(n³), space O(1).

## Fix a pair, binary search for the third

Sort the lengths. Take two positions i < j. A third length works when it sits after j and is less than the sum of the two. Binary search for the first length that is too long, and count the positions between j and that point. Time O(n² log n), space O(1) beyond the sort.

## Fix the longest, close in with two pointers

Sort the lengths. Take the longest side k, moving from the right end inward. Put one pointer at the start (i = 0) and one just before k (j = k − 1).

- If nums[i] + nums[j] > nums[k], every position from i up to j − 1 also reaches past nums[k] with j, because those lengths are at least nums[i]. Count j − i of them, then move j left.
- Otherwise nums[i] can't reach past nums[k] with any partner up to j, so move i right.

Then do the same for the next longest side. Time O(n²), space O(1) beyond the sort.

Here is `nums = [5, 3, 4, 8]`, sorted to `[3, 4, 5, 8]`:

| Longest (k) | i | j | Sum of the pair | Result | Total |
|---|---|---|---|---|---|
| 8 | 0 (3) | 2 (5) | 8 | not more than 8, move i | 0 |
| 8 | 1 (4) | 2 (5) | 9 | more than 8, count 2 − 1 = 1, move j | 1 |
| 5 | 0 (3) | 1 (4) | 7 | more than 5, count 1 − 0 = 1, move j | 2 |

The answer is 2: the triangles are 3, 4, 5 and 4, 5, 8. Each longest side takes at most n steps, so the scan is O(n²) in total.
