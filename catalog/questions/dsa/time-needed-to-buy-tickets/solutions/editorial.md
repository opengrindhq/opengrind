## Replay the queue second by second

Person `k` can't buy all their tickets at once. After each one they go to the back, and wait while others buy. How long they wait keeps changing, because people leave as they finish.

The simplest way is to act it out. Keep a queue, a list where people join at the back and are served from the front. Each entry holds a person and how many tickets they still want. Every second, serve the front entry. If that person wants more, add them at the back with one ticket fewer. Stop when person `k` buys their last ticket.

The picture below replays `tickets = [5, 1, 3, 4, 1]` with `k = 2`. Under the line is a grid with a column for each person. Each row is a round, in which everyone still in line gets one turn. Watch how far the last round gets.

<figure data-figure="replay"></figure>

The answer is 10. Round 3 is filled only up to person 2, because the replay stops there.

### Cost

Each step is one ticket bought, so the time is O(sum of tickets). With 100 people and 100 tickets each, that is at most 10,000 steps. The list keeps every entry it was given, so the space is O(sum of tickets) too.

This is fast enough here. But the time grows with the number of tickets, even when there are only two people.

## Count each person's share

Every second is one purchase. So the answer is the number of tickets bought by the time person `k` is done. The order they were bought in doesn't matter.

Look at the finished grid again, one column at a time. Person `k` wants `target = tickets[k]` tickets, one in each round, so they finish in round `target`. That limits everyone else:

- **Up to `k`:** they have a turn in every one of those rounds, so they buy at most `target` tickets.
- **Behind `k`:** in the last round, `k` buys before them and is done. They miss that round, so they buy at most `target - 1`.

Nobody buys more than they want. So each person's share is the smaller of their limit and `tickets[i]`. Add the shares.

The picture below fills the same grid, one person at a time. Watch where each column stops, and compare the columns on the two sides of `k`.

<figure data-figure="shares"></figure>

The shares are 3, 1, 3, 2 and 1. They add up to 10, the same as the replay.

### Why it's correct

The line never changes order: people go to the back in the order they were served. So in every round, those ahead of `k` have their turn before `k`, and those behind have it after. The two limits follow from that. Anyone who wants fewer tickets than their limit gets them all and leaves.

The easy mistake is to give everyone the same limit. On `tickets = [2, 3]` with `k = 0`, that counts 2 + 2 = 4. But person 0 buys at seconds 1 and 3, so the answer is 3.

### Cost

There is one pass over the line, with constant work for each person. That is O(n) time, however many tickets they want. We store only a few numbers, so it is O(1) space.
