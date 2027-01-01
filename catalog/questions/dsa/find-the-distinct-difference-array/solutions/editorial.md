## Recount both parts at every index

Counting distinct values is easy: put them in a set and read its size. What's hard is that the two parts change at every index.

The simplest way is to start again each time. At index `i`, build one set from the numbers up to and including `i`. Build another from the numbers after it. Subtract the second size from the first.

The picture below does this on the third example. Its grid has a row for each index and a column for each number. Watch the grid: every step reads the whole list again.

<figure data-figure="recount"></figure>

It is correct, because each entry is worked out directly from its two parts. It takes O(n²) time and O(n) space. With at most 50 numbers that is only 2,500 reads, so it would pass here. But neighbouring indexes have almost the same parts. Only one number moves from right to left, and we throw both sets away.

## Count the suffixes from the right, the prefix from the left

The left part is easy to keep. It gains one number per step, so one set can follow it.

The right part loses one number per step, and that is the problem. In the third example, the first 9 leaves the right part, but another 9 is still there. A set holds each value once, so it can't tell us.

The insight is to walk the other way. From the end of the list to the start, the right part only gains numbers. So one set can count every tail in a single pass. `suffix[j]` records how many distinct values there are from index `j` to the end.

The picture below fills `suffix`. Watch the 9 and the 1 when they come up a second time: the count stays the same.

<figure data-figure="tails"></figure>

Now walk from the start, adding each number to the set `prefix`. At index `i`, the left count is the size of `prefix`. The right part starts one place later, so its count is `suffix[i + 1]`. Counts like these, built from each end, are called prefix and suffix counts.

<figure data-figure="subtract"></figure>

### Why it's correct

Both sets only ever gain numbers, so each size is exactly the number of distinct values read so far. At index `i`, `prefix` has read the left part, and `suffix[i + 1]` was recorded after reading the right part.

`suffix` has one extra box at the end, holding 0. The last index reads it, because nothing comes after that index.

A tempting shortcut is to count the distinct values of the whole list once, then subtract the left count to get the right count. That fails when a value is in both parts. Take `[7, 7, 8]` at index 0. The total is 2 and the left part has 1, so the shortcut says the right part has 1. It holds 7 and 8, which is 2.

### Cost

Each walk reads every number once, and adding to a set takes constant time on average. So the time is O(n). The counts and the sets take O(n) space.
