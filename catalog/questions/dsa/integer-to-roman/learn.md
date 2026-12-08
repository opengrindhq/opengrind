## Pattern

Split the number into its decimal places and handle each one by a fixed set of symbols, from the largest value down.

## Key insight

Each decimal place has only a few ways to be written, and the subtractive pairs are the only exceptions to the largest-first rule. A table of those values, walked from the top, covers every case.

## Questions that lead there

1. Which symbols can stand for the value 4? How many symbols would that take if you only had I and V?
2. Could the pair IV for 4 ever be part of a larger place, such as 14?
3. For the number 49, which place does each symbol stand for?
4. If you always take the largest value that still fits, what can go wrong?
5. How many entries would a table of all the values and pairs need?
6. Once the table is written down, what does the loop have to do?

## Traps

- **Leaving out the pairs.** Ask: "How would you write 4 with only I and V?" Let them run `forty-four`.
- **Pairs across places.** Ask: "In IL, which decimal place does the I belong to, and which does the L?" Let them run `forty-nine`.

## Prerequisites

- Integer division and remainders.
- Writing a loop that adds to a string.
- The seven Roman symbols and their values.
