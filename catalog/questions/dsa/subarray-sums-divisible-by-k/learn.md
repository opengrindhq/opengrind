## Pattern

Walk the list once, keep a running total, and count how many earlier running totals had the same remainder.

## Key insight

The total of a piece is the difference of two running totals. That difference is a multiple of k exactly when the two running totals leave the same remainder. So each position can be matched against the counts of earlier remainders, without looking at any piece on its own.

## Questions that lead there

1. How many pieces are there for 30,000 numbers? Could you count the good ones without checking each one?
2. If you know the running total after each position, what is the total of the piece between two positions?
3. When is the difference of two numbers a multiple of k? What does that say about their remainders?
4. For one position, how many earlier positions could pair with it? How would you know that quickly?
5. Should the empty start count as a position? What piece does it stand for?

## Traps

- **Forgetting the empty start.** A piece that begins at the first number needs the empty running total. Let them run `single-hit`.
- **Negative remainders.** A remainder that keeps its sign does not match the same remainder written as a positive number. Let them run `negative-then-positive`.

## Prerequisites

- Running totals over a list.
- The remainder operation and how negative numbers behave with it.
