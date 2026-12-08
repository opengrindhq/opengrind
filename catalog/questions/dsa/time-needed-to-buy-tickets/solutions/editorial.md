## Replay the queue second by second

Keep the queue as a list of people with their remaining tickets. Each second, take the person at the front and make one purchase. If they still want more, add them to the back with one fewer ticket. Count the seconds, and stop when the person at position `k` makes their last purchase.

Every second is one purchase, so the number of steps is the total number of tickets. That is O(sum of tickets) time. At these limits it is quick.

## Count each person's share

Let `target = tickets[k]`. Person `k` needs exactly `target` rounds in the queue. In those rounds:

- A person at or before `k` gets at most `target` purchases, because they come round the queue no more often than `k` does.
- A person after `k` gets at most `target - 1` purchases, because person `k` buys their last ticket before they can buy their final one.

Add these capped counts for every position. This takes O(n) time and O(1) space.

On the first example, `tickets = [4, 2, 1]` and `k = 1`, so `target = 2`:

| Position | Tickets | Cap | Counted |
|---|---|---|---|
| 0 | 4 | at or before k, cap 2 | 2 |
| 1 | 2 | k itself, cap 2 | 2 |
| 2 | 1 | after k, cap 1 | 1 |

The total is `2 + 2 + 1 = 5`, the same as the replay.
