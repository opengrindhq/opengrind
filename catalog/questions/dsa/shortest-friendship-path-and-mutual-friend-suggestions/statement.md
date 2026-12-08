There are `n` users, numbered from 0 to `n - 1`. `graph[i]` lists the users who are friends with user `i`. Friendships go both ways: if `j` is in `graph[i]`, then `i` is in `graph[j]`. No list repeats a user, no user is their own friend, and the lists are in no particular order.

Given two users, `source` and `target`, return a list of three lists:

1. The shortest chain of friendships from `source` to `target`, as the users along the way, starting with `source` and ending with `target`. If several chains are equally short, return the one that is smaller when compared user by user as numbers. If no chain exists, return an empty list.
2. A list holding one number: how many friendships the chain has, or `-1` if there is no chain.
3. Friend suggestions for `source`: every user who is not `source` and is not already a friend of `source`, but shares at least one friend with `source`. Sort them by how many friends they share with `source`, most first. Ties go to the smaller user number.

If `source` equals `target`, the chain is just that user, and the number is `0`.

## Constraints

- `2 <= graph.length <= 10^5`
- `0 <= source < graph.length` and `0 <= target < graph.length`
- Every value in `graph` is a user from 0 to `graph.length - 1`, and no user appears twice in one list.
- The total number of friendships is at most `200,000`.
