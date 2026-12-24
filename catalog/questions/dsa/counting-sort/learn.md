## Pattern

Counting sort. When the values are integers in a small known range, count them instead of comparing them.

## Key insight

The order of the possible values is known before we read the list. Only the number of copies is missing. So count each value in its own slot, then write the slots out from lowest to highest.

## Questions that lead there

1. Show `question`. How would you usually put these in order, and what does each comparison tell you?
2. What are the smallest and largest values here? Which integers could appear between them?
3. You already know the order of those integers. So what do you still need to learn from the list?
4. If every possible value had its own counter, what would you do with each element?
5. A list index can't be negative. How could you move every value so that -3 uses index 0?
6. How many slots does that take from -3 to 5? Show `count`, then step through it.
7. Both 5s went to slot 8. What does the counter there tell you?
8. The slots are full. How do you get the values back from them, in order? Show `write`, then step through it.
9. What does a counter of 0 mean, and what does it cost?
10. How does the time change if the list stays short but the range grows to a billion?

## Traps

- **Using the raw value as an index.** Ask which index -10 would use. Let them run `negative-order-trap`.
- **Writing each value once.** Ask how many copies of 4 should come out of five 4s. Let them run `all-equal-run`.
- **One slot too few.** Ask how many integers there are from 7 to 7. `hi - lo` gives 0. Let them run `single-value`.
- **Counting with a map, then ordering its keys as text.** Ask whether "12" comes before "3" as text. Let them run `string-order-trap`.

## Prerequisites

- Lists and index arithmetic.
- Counting how often each value appears.
