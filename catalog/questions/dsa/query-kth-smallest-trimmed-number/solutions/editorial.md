## Sort the trimmed strings with their indices

Every query looks at the same strings, but cuts them to a different length. The order can change completely each time. In the second example, 9001 is the largest string, but its last three digits, 001, are the smallest piece.

By hand, you would cut the strings and pick out the smallest piece. Then you would pick the next smallest, until you reach place `k`. That works, but every pick reads the whole list again. With `k` near `n`, one query takes about n² comparisons.

One sort puts every piece in its place at once. We need to settle two things first: how to compare two pieces, and how to get back to the index.

### Comparing two pieces

A piece can have 100 digits, which is far too long for a 64-bit integer. So we would like to compare the pieces as text, as they are.

Text order is often wrong for numbers: it puts 100 before 42, because 1 comes before 4. The picture below shows what goes wrong, and why it can't happen here.

<figure data-figure="keep-zeros"></figure>

In one query, every piece has exactly `trim` digits. So the first characters always stand for the same place, and so do the second ones. The first digit that differs decides, exactly as it does for numbers. The zeros in front do that job, so leave them in.

### Keeping the index

Sorting moves the pieces around, and the answer is an index. So we store each piece in a pair with the index it came from: `(piece, index)`.

The pair settles ties too. Pairs are compared by their first part, and by the second only when the first parts are equal. So of two equal pieces, the lower index comes first, which is the rule in the statement.

The picture below runs all four queries of the second example. Index 0 and index 2 hold the same string, so every query has a tie. Watch the place of index 0 change as `trim` changes.

<figure data-figure="each-query"></figure>

Places count from 1 and list positions count from 0, so the answer is the index in `pairs[k - 1]`.

### Why it's correct

After the sort, the pieces stand from smallest to largest, and equal ones stand in input order. No two pairs are equal, because no two share an index. So there is only one possible order, and place `k` holds exactly one pair.

Each query cuts the original strings again. Cutting `nums` itself would lose digits that a later query needs.

The tie is where a near miss goes wrong. The picture below puts the higher index first, on `["00", "10", "01", "11"]`. It fails the three queries that have ties, and passes the one that has none.

<figure data-figure="later-first"></figure>

### Cost

Say there are `q` queries, and `n` strings of `m` digits. One sort makes about `n log n` comparisons, and each reads up to `m` digits. That is O(q · n · m · log n) time.

One query holds `n` pieces of up to `m` digits, so it takes O(n · m) space. At the limits this is about 7 million digit reads, which is quick.

With far more queries, don't sort again for a `trim` you have already seen. The order depends only on `trim`, so keep it and look up place `k`.
