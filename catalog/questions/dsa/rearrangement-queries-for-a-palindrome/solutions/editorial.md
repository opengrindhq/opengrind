## Walk every pair

A range can hold thousands of letters, so trying every order is hopeless. We need to know whether some order works, without looking for it.

Fold the string in half. A palindrome reads the same both ways, so position `i` must match position `n - 1 - i`. Write the second half backwards under the first, and each such pair becomes a column.

A query now covers a stretch of columns above and a stretch below. The picture shows one query of the fourth example, with the first range in green and the second in blue.

<figure data-figure="fold"></figure>

There are three kinds of column:

- **No range covers it.** Nothing can move, so the two letters must match already.
- **One range covers it.** The other letter is fixed. The range owes this column a copy of that letter.
- **Both ranges cover it.** Both sides can change, so it takes any letter that both ranges still have.

So walk the columns and let each range hand over the letters it owes. At the end, what the two ranges have left goes to the shared columns. Those can match only if both have the same letters left.

The picture walks three queries. Watch the counts of the letters each range still has.

<figure data-figure="walk"></figure>

The last query fails because green owes a y and holds none. A query can also fail with nothing owed at all. In the first example, each range is one letter, and both lie in the same column. One range is left with an a and the other with a b, so the column can't match.

### Why it is right

Every letter handed over is forced, so there was no other choice to make. The shared columns are the only free ones. With equal letters left, both sides write them in the same order, and every column matches.

### Cost

Each query counts its letters and walks up to `n / 2` columns. That is O(n × q) time for `q` queries. With 100,000 letters and 100,000 queries, it is about 5 billion columns. The space is O(1), for two sets of 26 counts.

## Letter counts from prefix counts

The walk only ever adds up two things over a stretch of columns: letters, and mismatches. The string never changes, so we can count both once.

Read the columns from the left. After each one, store how often every letter has appeared above, how often below, and how many columns did not match. These stored rows are called prefix counts.

<figure data-figure="running"></figure>

Two stored rows count any stretch. The row at its end covers everything up to there. Subtract the row just before it, and only the stretch is left.

<figure data-figure="two-rows"></figure>

Now each query is a few subtractions.

1. **Fixed columns.** Add the mismatches under each range, then take away those under both, which were counted twice. If that is fewer than all the mismatches, one of them is out of reach, and the answer is false.
2. **What a range owes.** The first range owes the letters below it, except in the shared columns. The second owes the letters above it, with the same exception.
3. **What is left.** Subtract what a range owes from what it holds. The two results must be equal, and no count may be below zero.

The picture answers the same three queries.

<figure data-figure="ledger"></figure>

### The check that is easy to miss

Look at the last query again. Both ranges are left with the same counts, so a check for equality alone says true. But the count for y is -1: each range owes a y it does not have. Equal counts are not enough. They must also be zero or more. The test `left-range-lacks-letter` catches this.

### Cost

Storing the rows copies 26 counts for each column, and each query does a few subtractions for each of 26 letters. That is O(n + q) time, with 26 as the constant: O(26 × (n + q)). The space is O(26 × n) for the rows.
