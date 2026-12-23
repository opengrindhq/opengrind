## Pattern

Dynamic programming over prefixes: cut a list into pieces by trying every last piece, on best totals already worked out.

## Key insight

Every split ends with a last piece of 1 to k numbers. The part in front of it is the same question on a shorter list, already answered. As the last piece grows by one number, its largest is the old largest or the new number.

## Questions that lead there

1. Show `question`. If a piece holds 2, 8 and 3, what does it add to the total?
2. Cut full pieces of 3 from the left. What total do you get? Can you find a better split?
3. No first cut is safe to pick. What can you say for sure about the last piece? How long can it be?
4. Say you fix the last piece. How should the numbers in front of it be cut, and does that depend on the last piece?
5. Show `last-piece` and step through it. At each step, what does the last piece give, and what does the box in front add? Why does box 4 keep 27 when the piece of 2 is tried?
6. Why is the box in front always final by the time it is read?
7. How many numbers does each step read to find the largest? Which of them were read a step earlier?
8. When the piece takes in one more number, what are the only two values its largest can be?
9. Show `carry-largest` and step through it. What does each cell need, apart from the cell to its right? Why does each row start afresh?

## Traps

- **Cutting full pieces from the left.** Ask what happens if the first piece is shorter. Let them run `fixed-blocks-trap`.
- **Stopping one short of k.** Ask whether a piece of exactly k numbers is allowed, and what it gains. Let them run `pair-beats-singles`.
- **Multiplying by the piece's first or last number.** Ask which value every number in the piece turns into. Let them run `one-tall-middle`.
- **A 32-bit total.** Let them run `sum-past-32-bits`.

## Prerequisites

- Lists, and a loop inside a loop.
- Filling a list from left to right using earlier entries.
- Keeping the largest value seen so far.
