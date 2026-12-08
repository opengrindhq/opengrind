## Pattern

Answer many questions about a changing state by working out the state once, in time order, and then looking up the answer for any moment.

## Key insight

The leader changes only when a vote arrives. So the answer for any time is the stored leader after the last vote before it. A search over the sorted times finds that vote.

## Questions that lead there

1. If you had to answer each query by replaying the votes, how much work would one query take?
2. When does the leader change: only at a vote, or also between votes?
3. If you know the leader after every vote, what do you need to answer a query at time t?
4. How would you find the last vote at or before t in a sorted list?
5. What should happen to the leader when two candidates tie?

## Traps

- **Newest vote is the leader.** Ask whether the newest vote always belongs to the leader. Let them run `latest-not-leader`.
- **Ties.** Ask which vote is the newest when two candidates tie. Let them run `tie-goes-to-latest`.
- **Replaying for every query.** Ask how many votes a query walks, and how many queries there are. Let them run `random-election` and compare the work with a stored answer.

## Prerequisites

- Counting with a map.
- Binary search on a sorted list.
- Building a class that keeps state between calls.
