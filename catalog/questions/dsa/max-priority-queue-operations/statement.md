You are given a list of operations to run on a max priority queue, which starts empty. The operations come as two parallel lists of the same length, `kinds` and `values`.

If `kinds[i]` is `1`, the operation is a push: add `values[i]` to the queue. If `kinds[i]` is `2`, the operation is a pop: remove the largest value in the queue and report it. If the queue is empty, a pop reports `-1` and removes nothing. For a pop, `values[i]` is `0` and is ignored.

Return the reported results of all the pop operations, in the order the pops happen. If there are no pop operations, return an empty list.

## Constraints

- `1 <= kinds.length == values.length <= 10^5`
- Each `kinds[i]` is `1` or `2`.
- For a push, `0 <= values[i] <= 10^9`. For a pop, `values[i]` is `0`.
