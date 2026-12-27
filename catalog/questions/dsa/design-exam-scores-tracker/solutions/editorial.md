## Scan every record

One query is easy. The hard part is that there can be tens of thousands of them, and each may cover almost every record.

The simplest way is to keep the records in a list and do nothing until a query comes. Then read every record, and add its score if its time is in the range.

The picture below runs the three queries of the first example. Watch the grid: each query fills a whole row, even the one that finds nothing.

<figure data-figure="read-all"></figure>

It is correct, because no record is skipped. But one query takes O(n) time for `n` stored records. With 50,000 records and 50,000 queries, that is 2.5 billion checks. The records take O(n) space.

## Running totals and binary search

New records always come with a later time. So the list is already sorted, and the records in any time range are neighbours: one unbroken block. A query then needs only two things, where the block starts and stops, and what the block adds up to.

### The total of a block

A record never changes once it is stored. So when it arrives, write down the total so far. Let `prefix[k]` be the total of the first `k` scores. It starts with a single 0, since nothing comes before the first record.

The picture below stores the three records. Each one costs one addition, however many came before.

<figure data-figure="running-totals"></figure>

Now take a block of neighbours. Call its first record `lo`, and the first record after it `hi`. The total at `hi` holds the block and everything before it. The total at `lo` holds only what came before. Subtract, and the block is left:

`total_score = prefix[hi] - prefix[lo]`

The picture below answers the same three queries this way. Watch the orange scores: both totals hold them, so they cancel.

<figure data-figure="subtract"></figure>

These stored totals are called prefix sums.

### Finding the two ends

Reading the times one by one to find `lo` and `hi` would be slow again. But the times are sorted, so one look can settle many records. If the middle time is too early, so is everything before it. If it is late enough, so is everything after it. Halving what is left like this is called binary search.

Both ends are the same search with a different value:

- `lo` is the first record at `start_time` or later.
- `hi` is the first record after `end_time`. Times are integers, so that is the first one at `end_time + 1` or later.

Three records are too few to show the halving, so the picture below runs the third example, with six. Orange records are too early, green ones are late enough, and plain ones are still unknown.

<figure data-figure="find-ends"></figure>

If every record is too early, the search returns the place past the last one. The last total sits exactly there.

### Why it's correct

Every record before `lo` is earlier than `start_time`, and every record from `hi` on is later than `end_time`. So the block between them is exactly the range. When no record fits, `lo` and `hi` are the same place and the answer is 0.

The trap is the end. The range counts a record stamped exactly at `end_time`, so `hi` must land after it. The picture below searches for `end_time` itself and loses that record.

<figure data-figure="end-left-out"></figure>

### Cost

`record` appends one time and one total, so it is O(1) on average. A query runs two searches, and each halves the unknown records every step: O(log n) time. For 50,000 records that is at most 16 looks a search. The times and totals take O(n) space.
