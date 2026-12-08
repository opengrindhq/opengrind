## Pattern

A product built one factor at a time, either by a loop that carries a running value or by a recursion that peels off one factor per call.

## Key insight

Each answer is the previous answer times one new whole number. Start from the smallest answer, the empty product of 1, and keep multiplying.

## Questions that lead there

1. What are the answers for 1, 2, 3 and 4? How is each one built from the one before?
2. What is the first number you multiply by when n is 1? When n is 2?
3. What should the answer be when n is 0, and which part of your method produces it?
4. Could a function that calls itself produce the same answers? What would it need in order to stop?
5. How many multiplications does your method do for a given n?
6. Where is the answer kept while you work on it, and how large can it get?

## Traps

- **Forgetting zero.** Ask: What does your loop, or your recursion, do when n is 0? Let them run `zero-factorial`.
- **Starting the product at zero.** Ask what zero times anything gives. Let them run `one`.
- **Using a 32-bit integer.** Ask how large the answer is by 13. Let them run `thirteen-overflows-int32`.

## Prerequisites

- Loops over a range of whole numbers, including a range that is empty.
- Recursion with a base case, at least informally.
- Integer multiplication, and what happens when a value gets too big for its type.
