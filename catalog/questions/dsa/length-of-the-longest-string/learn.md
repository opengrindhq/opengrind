## Pattern

One pass over the list with a running maximum: one number that holds the best length so far.

## Key insight

A string that isn't longer than the best so far can't change the answer, so it can be forgotten at once. One number is enough. It starts at 0, because an empty string has length 0.

## Questions that lead there

1. Show `question`. Which string is the longest, and what number do we return?
2. Does it matter which letters are in a string?
3. What is the length of an empty string? What about a string of two spaces?
4. If you had all the lengths, what is a simple way to find the largest? Show `sort-all`, then step through it.
5. At the last step, how many of the sorted lengths did we read?
6. You have read three strings so far. What is the least you must remember about them?
7. What should that number be before you read anything? Show `scan` at its start.
8. Before each step: will the blue line move? What decides that?
9. Step to `"zebra"`, which ties the line. Why does nothing change?
10. What if you compared each string only with the one before it? Show `beside-previous`, then step through it.

## Traps

- **Starting the best at 1.** Ask what the answer is when every string is empty. Let them run `two-empty`.
- **Comparing with the string before.** Ask: "Is a string longer than its neighbour always the longest?" Let them run `example-4`.
- **Sorting the strings themselves.** Ask what order sorted words come in. Let them run `best-inside`.
- **Not counting spaces.** Every character counts as 1. Let them run `whitespace`.

## Prerequisites

- Arrays and a single pass over them.
- Reading the length of a string.
