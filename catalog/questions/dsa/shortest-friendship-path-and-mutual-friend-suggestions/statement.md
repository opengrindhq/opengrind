There are `n` users, numbered from 0 to `n - 1`. `graph[i]` lists the friends of user `i`, in no particular order. Friendships go both ways: if `j` is in `graph[i]`, then `i` is in `graph[j]`. No list repeats a user, and nobody is their own friend.

Given two users, `source` and `target`, return a list of three lists:

1. **The chain.** The shortest chain of friends from `source` to `target`: the users along the way, both ends included. If several chains are equally short, return the smallest: at the first place where two chains differ, the smaller user number wins. If there is no chain, this list is empty.
2. **Its length.** A list with one number: how many friendships the chain has, or `-1` if there is no chain.
3. **Suggestions for `source`.** Every user who shares at least one friend with `source`, but is not `source` and not already a friend. Those who share the most friends come first. On a tie, the smaller user number comes first.

If `source` equals `target`, the chain is just that user, and its length is `0`.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= graph.length <= 10^5`
- `0 <= source < graph.length` and `0 <= target < graph.length`
- Every value in `graph` is a user from 0 to `graph.length - 1`.
- There are at most `200,000` friendships in total.
