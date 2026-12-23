## Pattern

A running total from the front of the list, and a map that counts how many times each total has come up.

## Key insight

A piece's sum is the running total at its end minus the running total just before its start. So the pieces that end here and sum to `k` are counted by one question: how many times did the current total minus `k` come up before?

## Questions that lead there

1. Show `question`. Can you find a piece that adds up to 5? Is there another?
2. How would you count them all with no cleverness? Show `every-piece`, then step through it.
3. How many pieces is that for 20,000 numbers?
4. In that picture, a row reached 3 and then moved off it. What kind of number makes that happen?
5. Keep one total from the front of 2, 1, -1, 3. What is it after each number?
6. The total at the end is 5, and before the 1 it was 2. What does the piece 1, -1, 3 sum to?
7. So if the total now is 5 and `k` is 3, what must the total have been before a piece that counts?
8. How could you know how many times that total came up, without looking back? Show `running-totals`, then step through it.
9. Why does the table start with total 0 counted once?
10. Which comes first at each number: looking up, or counting the new total? What breaks when `k` is 0?
11. Would a sliding window work instead? Show `window`, then step through it.

## Traps

- **Remembering only whether a total was seen.** Ask: "If the needed total came up twice, how many pieces end here?" Let them run `all-zeros-count`.
- **Using a sliding window.** Ask: "Can two pieces with the same end both sum to k?" Let them run `repeated-total`, then show the sliding window picture and step through it.
- **Leaving out the empty start.** Ask what the first piece in `one-element-hit` needs to find in the table.
- **Counting the new total before the lookup.** With k as 0, each number then finds its own total. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map from a key to a count.
