## Pattern

Scan once and keep a few running best totals, one for each way the scan can stand right now.

## Key insight

For the next element, only the number of taken elements just before it matters: none, one or two. Three running totals cover every case, so the whole history can be dropped.

## Questions that lead there

1. Write the brute force on paper. How many choices are there for 10,000 elements?
2. Which choices are invalid? Describe the forbidden pattern in your own words.
3. If you know the best sum up to the element before this one, what do you need to know about how that sum ended?
4. After you skip an element, can any next move use that state?
5. How many separate ways of ending do you need to track?

## Traps

- **Forbidding two in a row.** Ask whether two taken elements side by side are allowed here. Let them run `house-robber-trap`.

## Prerequisites

- Reading a loop that updates several variables at once.
- Dynamic programming over a list, one element at a time.
