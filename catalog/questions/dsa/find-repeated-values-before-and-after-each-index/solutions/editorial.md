## Scan both sides of every position

Each position asks two questions: is there a copy of my value after me, and is there one before me? One copy can answer only one of them, so the two sides must be kept apart.

The simplest way is to look. From position `i`, scan right until a copy turns up or the list ends. Then scan left the same way. Each scan that finds a copy writes a `1` in its own string.

The picture below runs this on `nums = [4, 2, 4, 4, 7]`. In the grid, the row is the position asking and the column is the value it is compared with. Crossed cells found a different value, and green cells found a copy.

<figure data-figure="both-scans"></figure>

It is correct, because a scan stops early only when it has found its copy. But a value with no copy is compared with the whole list. Watch the rows of 2 and 7. If all 100,000 values differ, that is about 10 billion comparisons. So this takes O(n²) time. The two strings take O(n) space.

## Two passes with a set of seen values

The scan to the right from position 1 reads every value after it. The scan from position 2 then reads position 3 again, and the scan from position 3 reads position 4 again. We keep reading the same part of the list.

Walk from the right end instead, and remember every value you pass. At any position, the values passed so far are exactly the values after it. So "is there a copy after me?" becomes "have I passed this value already?"

Keep the passed values in a hash set, a store that says whether a value is in it in constant time on average. At each position:

1. Ask the set for the current value. If it is there, write `1` at this position.
2. Add the value to the set.

The picture below fills the first string. The shaded values in the list are the ones passed. In the grid, one lookup settles every blank cell in a row, where the scan compared them one at a time.

<figure data-figure="from-the-right"></figure>

The second string asks about the other side, so walk the other way. Start at the left end with a new, empty set, and do the same two steps. Now the values passed are exactly the ones before the current position.

<figure data-figure="from-the-left"></figure>

The answers are `10100` and `00110`.

### Why it is correct

When a position asks, the set holds every value on one side of it and nothing else. So a hit means a copy on that side, and a miss means there is none.

Three slips break this:

- **Adding before asking.** The value then finds itself, and every flag is `1`. On `nums = [7]` both strings come out as `1`, but both should be `0`.
- **Using the first walk's set again.** The second walk then starts with every value already in the set, so the second string is all `1`s.
- **Counting copies in the whole list.** A count above 1 doesn't say which side the copy is on. On `nums = [2, 1, 2, 1]` both strings come out as `1111`, but they should be `1100` and `0011`.

### Cost

Each walk does one lookup and one add per position. That is O(n) time on average. The set can hold every value in the list, and the strings have one character per position, so it is O(n) space.
