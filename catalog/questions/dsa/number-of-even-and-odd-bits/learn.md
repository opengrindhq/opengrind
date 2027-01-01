## Pattern

Walk the bits of a number from the lowest up: read the lowest bit, drop it, and keep the position in a counter.

## Key insight

The lowest bit is always position 0, however long the number is. Starting there, the position is just the number of bits already dropped.

## Questions that lead there

1. Show `question`. Which end is position 0, and is 0 even or odd?
2. Which positions hold a one here, and which count does each one join?
3. Write the number as text and read it from the left. How can you tell a digit's position? Show `text-walk`, then step through it.
4. What if you used the text index as the position? Show `from-left`, then step through it.
5. Why does that mistake give the right answer for some numbers?
6. Which bit has a position you know without the length of the number?
7. How do you read only that bit, and how do you get to the next one?
8. Show `bit-walk`, then step through it. What does the second row hold after each step?
9. What should happen to the position when the bit is a zero?
10. When nothing is left of n, why is it safe to stop?

## Traps

- **Numbering from the left.** Ask: "How many digits stand to the right of that one?" Let them run `eight`.
- **Moving the position only after a one.** Ask whether a zero uses up a position. Let them run `example-2`. The other two examples pass with this mistake.
- **Stopping while one bit is left.** A loop that runs only while n is greater than 1 never reads the top bit. Let them run `one`.
- **Returning the counts in the wrong order.** Ask which count comes first in the answer. Let them run `example-1`.

## Prerequisites

- Writing a small number in binary.
- Telling even from odd with a remainder.
- A loop that runs until a number reaches zero.
