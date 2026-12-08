## Pattern

Counting matching pairs by looking up a partner in a table, instead of checking every pair.

## Key insight

Two values can only make a pair when they sit exactly `k` apart. So you never need to compare values that are far apart. Count how many copies each value has, then multiply each value's count by the count of its partner.

## Questions that lead there

1. How many pairs of positions are there for 200 values? Is checking them all too slow?
2. For one value, which other values could make a pair with it?
3. If the value 5 appears three times, how many pairs does it make with a 4?
4. Is it a problem that a pair might be seen once from each end?
5. What does a table of how often each value appears let you look up quickly?

## Traps

- **Looking at neighbours only.** Ask whether a matching pair has to sit side by side. Let them run `neighbours-trap`.
- **Requiring the larger value first.** Ask what happens when the smaller value comes first. Let them run `smaller-first-trap`.
- **Keeping only distinct values.** Ask how many pairs a value makes when it appears three times. Let them run `repeated-values-trap`.

## Prerequisites

- Lists and a single pass over them.
- Reading "absolute difference" as "the gap, whichever way round".
- Basic counting: if one thing has a choices and another has b, there are a times b pairs.
