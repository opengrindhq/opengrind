## Pattern

Work out every answer once, in time order, and write it down. Then use binary search on the times to find which answer a query needs.

## Key insight

The leader can change only when a vote is cast. So one leader written down per vote covers every moment, and a query only has to find the last vote cast at or before its time.

## Questions that lead there

1. Show `question`. Who leads at time 40, and why is it not the candidate with the newest vote?
2. At time 25 two candidates have one vote each. Who leads, and which rule decides it?
3. How would you answer one query with no cleverness at all? Show `replay`, then step through it.
4. Which votes were counted more than once? How many votes is that for 5,000 votes and 10,000 queries?
5. Nobody votes between time 20 and time 30. Can the leader change in between?
6. So how many different answers do you ever need to know? Show `build`, then step through it. Before each step, ask who will lead.
7. The leaders are written down. Which vote does `q(25)` need?
8. Show `look-up`. The middle vote is after the time asked for. Which votes can you cross out with that one look?
9. The middle vote is not after the time asked for. Which votes can go now, and why must the middle one stay?

## Traps

- **Taking the newest vote's candidate as the leader.** Ask how many votes each candidate has at that time. Let them run `latest-not-leader`.
- **Keeping the old leader on a tie.** Ask whose vote came last when the totals meet. Let them run `tie-goes-to-latest`.
- **Leaving out a vote at exactly the time asked for.** It counts. Let them run `tie-at-query-time`.
- **Finding the first vote at or after the time asked for.** Between two votes, that vote has not been cast yet. Let them run `huge-times`.
- **Rounding the middle down.** With two votes left the search can get stuck. Let them run `example-4`.

## Prerequisites

- Counting with a hash map.
- Binary search in a sorted list.
- A class that keeps data between calls.
