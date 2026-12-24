## Count, then sort by count and value

Where a number goes depends on how many copies it has. We can't know that until we have read the whole list.

We could scan the list for a number's count every time the sort compares two numbers. But those scans find the same counts again and again. So read the list once and keep each count in a hash map, which looks up a number's count in one step.

The picture below counts the fourth example, `[5, -3, 5, -3, -7]`. Watch what the final piles leave undecided.

<figure data-figure="count"></figure>

`-7` has the fewest copies, so it goes first. But `5` and `-3` both appear twice. The next picture sorts by count and ignores that tie. Look at the last step.

<figure data-figure="count-only"></figure>

The copies of `5` are split up, because the sort was told that `5` and `-3` are equal. A rule for ties fixes the order, and it also keeps the copies together.

So give each number a key with two parts, `(count, -value)`. Keys are compared by their first parts, and by the second only when those tie. The minus sign is there because a sort puts small keys first, and we want the larger number first. The picture below makes each key and then sorts.

<figure data-figure="key"></figure>

In C++, Java and JavaScript, the code passes the sort a function that compares two numbers. It checks the same two things: the smaller count first, then the larger number.

### Why it is correct

The first part puts rarer numbers first. The second part puts the larger number first when counts tie. Two different numbers never share a key, because their second parts differ. So only copies of one number have equal keys, and nothing can stand between them.

Two near-misses each break the rule for ties:

- **Sorting by count alone.** On `[5, 7, 5, 9, 7, 9]` every count is 2. In Python the list comes back unchanged, but the answer is `[9, 9, 7, 7, 5, 5]`.
- **Forgetting the minus sign.** On `[2, 2, 1, 1, 3, 3, 5, 5]` the key `(count, value)` puts the 1s first. The answer starts with the 5s.

### Cost

Counting reads each of the `n` numbers once, which is O(n). Sorting them takes O(n log n) time, and that is the larger part. The counts and the sorted list take O(n) space.
