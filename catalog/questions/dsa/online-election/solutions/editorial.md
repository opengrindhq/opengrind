## Count the votes again for every query

A query can ask about any moment in the past, so knowing who leads now is not enough. The plain way is to go back and count.

For `q(t)`, start with no votes counted. Read the votes from the first one and stop at the first vote after `t`. A hash map holds each candidate's total. After each vote, compare the total of the candidate who just got it with the leader's total.

- If it is higher, they take the lead.
- If it is equal, they also take the lead. This vote is the newest, and a tie goes to the newest vote.
- If it is lower, nothing changes.

The picture below runs the fourth example, one query per step. Watch the rows fill: every query starts again at the first vote.

<figure data-figure="replay"></figure>

This is correct, but the same votes are counted over and over. A query takes O(n) time for n votes. With 5,000 votes and 10,000 queries, that can be 50 million votes read. Space is O(n), for the stored votes and the totals.

## Store the leader after each vote, then look up by time

The leader can change only when a vote is cast. Between two votes, no total moves, so whoever led after the first of them still leads.

So there are only n answers to know, one for each vote. We can count the votes once, when the object is made, and write down the leader after every vote.

The picture below does that. Each candidate has a row, and each filled cell is a vote. Watch time 40: candidate 3 gets the newest vote, but the leader stays 4.

<figure data-figure="build"></figure>

Now a query has no counting left to do. It needs the last vote cast at or before `t`, and the leader under it is the answer.

The times only grow, so one look at the middle vote settles a whole side.

- **The middle vote is after `t`.** It is too late, and so is every vote after it. Drop them all.
- **The middle vote is at or before `t`.** It counts, so nothing before it can be the last one that counts. Drop those, but keep the middle one.

This is binary search. The picture below runs the three queries. The blue times are the votes still possible.

<figure data-figure="look-up"></figure>

### Why it is correct

The first vote counts for every query, because no query comes before it. So the vote we want exists, and it starts out between `lo` and `hi`. Each look drops only votes that are too late, or votes with a later one that counts. When one vote is left, it is the one we want.

The tie rule needs `>=` when totals are compared. With `>`, a tie keeps the old leader. On the test `tie-goes-to-latest`, the votes go 2, 3, 2, 3, and that mistake answers 2 at time 4. The answer is 3.

The middle is rounded up: `(lo + hi + 1) / 2`. With two votes left, rounding down picks the first. If that vote counts, `lo` stays where it is and the search never ends.

### Cost

Making the object counts each vote once, which is O(n) time. The times, leaders and totals take O(n) space. Each query halves the votes left, so it takes O(log n) time. For 5,000 votes that is at most 13 looks.
