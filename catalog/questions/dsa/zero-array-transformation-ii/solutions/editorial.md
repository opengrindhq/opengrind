## Apply each query and test every element

Go through the queries in order. Apply each one to every element it covers, then check whether each element has been covered enough. The first `k` where every element is covered enough is the answer. If the array is already all zeros, the answer is 0.

This is correct. But a query can cover the whole array, and there can be 100,000 queries, so the work is O(q · n) in the worst case.

## Search over the number of queries

Two facts make a shortcut possible. First, more queries never hurt: each one only adds to what an element can lose. Second, for a fixed `k`, an element can reach zero exactly when the total of the values of the first `k` queries that cover it is at least its value. So "k works" is monotone: once it works, every larger k works too.

So binary search for the smallest `k` that works. Testing one `k` takes O(n + k) time with a difference array: add `val` at `l` and subtract it at `r + 1` for each of the first `k` queries, then take running totals. Each test is O(n + q), and the search makes O(log q) tests. The check for `k = q` decides between an answer and `-1`.

Walk through the second example, `nums = [2, 0, 1]`, with queries `[0, 2, 1]`, `[0, 0, 2]` and `[2, 2, 1]`. After one query the covered amounts are `[1, 1, 1]`, and index 0 needs 2, so `k = 1` fails. After two queries they are `[3, 1, 1]`, which covers `[2, 0, 1]`, so `k = 2` works and is the answer.

Time is O((n + q) · log q) and space is O(n).
