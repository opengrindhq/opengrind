## Check every copy

For each element of `arr2`, look for an equal value in a copy of `arr1`. If it's there, remove it so it can't be used again. If it isn't, the answer is false. Removing the partner matters: otherwise one copy in `arr1` could satisfy every copy of that value in `arr2`. This is correct, but each search and removal can scan up to `n` values, so it's O(n*m) time and O(n) space for the copy.

## Tally and spend

Count how many times each value appears in `arr1`. Then walk `arr2`. For each value, look at its count. If the count is zero, that value has run out, so return false. Otherwise subtract one and move on. If the walk finishes, every value of `arr2` had its own copy.

On the first example, `arr1 = [5, 8, 2, 9, 4]` and `arr2 = [9, 2]`. Every count in `arr1` is one. The count for 9 drops from one to zero, then the count for 2 drops from one to zero. Nothing ran out, so the answer is true.

On the second example, `arr1 = [7, 7, 3]` and `arr2 = [7, 7, 7]`. The count for 7 is two. The first two 7s bring it to zero, and the third 7 finds zero, so the answer is false.

Counting costs O(n) and the walk costs O(m), so the total is O(n + m) time. The map holds at most `n` distinct values, so the space is O(n).
