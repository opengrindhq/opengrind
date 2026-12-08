## Pattern

Range queries over a fixed array, where each answer is the best contiguous run inside the range, and many queries share the same array.

## Key insight

A stretch of values can be summarised by four numbers: its total, its best prefix, its best suffix, and its best subarray. Two neighbouring stretches merge into one using only the four numbers from each side, because any subarray either lies on one side or crosses the join. A crossing subarray is the best suffix on the left plus the best prefix on the right.

## Questions that lead there

1. Write the scan for one query. What does it cost across 100,000 queries?
2. If a range is split at its middle, which subarrays does the answer for each half miss?
3. What does a subarray that crosses the middle look like? Which part sits on the left, and which on the right?
4. For a stretch on the left, what is the most useful thing to know about its right end?
5. Can two summaries be combined into the summary of their union?
6. Once that works, how many summaries does one query need, and how would you pick them?

## Traps

- **Splitting only at the middle.** Ask which subarrays are never checked. Let them run `crossing-middle`.
- **Allowing an empty subarray.** Ask whether zero is a legal answer here. Let them run `all-negative`.
- **Overflow.** A sum of many values near one billion needs more than 32 bits. Let them run `overflow`.

## Prerequisites

- Kadane's scan for the best contiguous run in one array.
- Divide and conquer, and why a split can miss work that crosses it.
- Basic binary trees stored in an array.
