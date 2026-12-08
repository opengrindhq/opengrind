## Count the votes again for every query

For a query time `t`, the leader is found by replaying every vote cast at or before `t`. Keep a count per candidate, and after each vote, make that candidate the leader if their count is now at least the leader's count. A tie goes to the newest vote, because the candidate who just voted is the one who now has the most recent vote.

This is correct. But every query walks up to 5000 votes, and there can be 10,000 queries. That is up to 50 million vote steps in all, far more than the method below, though within the limits.

## Store the leader after each vote, then look up by time

The leader only changes when a vote is cast. So replay all the votes once, when the object is built, and store the leader after each vote. Use the same counting rule as above.

A query at time `t` wants the leader after the last vote cast at or before `t`. The times are sorted, so a binary search finds that vote, and the stored leader is the answer.

On the first example, `persons = [1, 2, 2, 1]` and `times = [1, 3, 5, 7]`: the stored leaders are `1, 2, 2, 1`. The query `q(4)` finds the last vote at or before time 4, which is the vote at time 3, and returns the stored leader `2`.

Building takes O(n) time and space. Each query takes O(log n) time for the search.
