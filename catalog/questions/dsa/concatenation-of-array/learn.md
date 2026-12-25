## Pattern

Index arithmetic: work out where each value lands, then fill a list of known size in one pass.

## Key insight

The second block starts at position `n`. So the value at position `i` belongs at position `i` and at position `i + n`, and one pass can write both.

## Questions that lead there

1. Show `question`. How long is the new list compared with `nums`?
2. What is the simplest way to fill it, even with two loops? What does that cost?
3. At which position does the second block start? Why that one?
4. The first value of `nums` lands in two places. Which two?
5. Now take the value at position `i`. What are its two places?
6. So how many passes over `nums` do you need? Show `copy-twice`, then step through it.
7. Is any place written twice, or never? How do you know?
8. Why must every solution take at least O(n) time?

## Traps

- **Writing the second block backwards.** Ask: "Which value should the second block start with?" Let them run `reversed-copy-trap`.
- **Dropping repeated values.** Ask: "How many values must the answer have?" Let them run `dedupe-trap`.
- **Adding the second block onto the input list.** Ask what the question says about the input. The tests may not catch this one, so say it out loud.

## Prerequisites

- Lists, and positions that start at 0.
- A single pass over a list.
