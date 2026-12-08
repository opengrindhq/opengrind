## Try every subset

Each item is either in the bag or out, so there are 2^n subsets. Check each one: if its total weight is within the capacity, compare its total value with the best so far. That is correct, and it takes O(2^n * n) time. With 500 items it could never finish, though it is fine for a dozen or so.

## One row of best values

Keep one row `best`, where `best[room]` is the largest value that fits in a bag of size `room`, using the items seen so far. Start with all zeros. For each item, update the row from the largest room down to the item's weight:

`best[room] = max(best[room], best[room - weight] + value)`

Going down matters. When `best[room - weight]` is read, it still holds the value from before this item, so the item is never counted twice. The answer is `best[capacity]`. Time is O(n * capacity), and space is O(capacity).

Take the first example, `values = [1, 4, 5, 7]`, `weights = [1, 3, 4, 5]`, `capacity = 7`. The row starts as all zeros. After the first item (value 1, weight 1) it reads `0, 1, 1, 1, 1, 1, 1, 1`. After the second (value 4, weight 3) it reads `0, 1, 1, 4, 5, 5, 5, 5`. After the third (value 5, weight 4) it reads `0, 1, 1, 4, 5, 6, 6, 9`. The fourth item (value 7, weight 5) does not beat that for room 7, so the answer is `9`.
