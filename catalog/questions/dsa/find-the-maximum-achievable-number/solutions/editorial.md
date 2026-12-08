## Add twice the move budget

A reachable `x` is one that can meet the current `num` within `t` moves. In each move, `x` goes down by one and `num` goes up by one, so the gap between them shrinks by two. Moving them the other way would only widen the gap, so the best plan is to close the gap in every move.

Start with `x` above `num` by some gap `g`. After `m` moves that all shrink the gap, the gap is `g - 2m`. For `x` to meet `num` in at most `t` moves, `g` can be at most `2t`. So the largest reachable `x` is `num + 2t`, and the answer is reached by using all `t` moves to close the gap.

On `num = 10` and `t = 3`, the gap starts at 6 and closes by 2 each move: the moves go `x = 16, num = 10`, then `x = 15, num = 11`, then `x = 14, num = 12`, then `x = 13, num = 13`. Here `x` meets `num` after three moves, so the answer is 16.

The time is O(1), since the answer is one formula. The space is O(1).
