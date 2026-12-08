## Scan the history for each key

Keep the entries for each key in the order they were set. Since timestamps only increase, the list is already sorted. To answer a get, start at the newest entry and walk back until one is not after the query time. That entry is the answer, or the answer is an empty string if the walk runs out.

This is correct, and it is easy to write. But each get can walk the whole history. With 100,000 sets and gets on one key, the walks add up to billions of steps.

## Binary search over the sorted timestamps

Keep two lists for each key: the timestamps and the values, in the same order. The timestamps stay sorted, because each set arrives later than the one before. For a get, search the timestamps for the position just after the last one at or before the query. The value one place before that position is the answer. If no timestamp is that early, the answer is an empty string.

Each get takes O(log n) time, and each set takes O(1) amortised time. The space is one entry per set.

## A walk through example 1

For the key `colour`, the timestamps are 2 and 6, with values red and blue. A get at time 5 finds that one timestamp, 2, is at or before 5, so the answer is red. A get at time 9 finds both, so the answer is the value at 6, blue. A get at time 1 finds none, so the answer is an empty string.
