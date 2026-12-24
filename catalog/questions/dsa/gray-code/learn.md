## Pattern

Build the answer for n bits from the answer for one bit less. Each new bit doubles the list and keeps the rule true. The result is the reflected Gray code.

## Key insight

Copy the list so far backwards and set the new bit in every copy. The copy then starts at the number where the first half ended, so only the new bit differs at the join. The last copy is of 0, so it is the new bit alone, one bit from the start.

## Questions that lead there

1. Show `question`. Which digit changes on each row, and what does the last row have to match?
2. What is the simplest order to try? Show `count-up`, then step through it. Where does it break first?
3. Look at the rows for 4 to 7 without their first digit. Where have you seen them before?
4. The first half ends at 3. Where does its copy start, and how many bits is that jump?
5. Which number should the copy start from, so that only the new bit changes? And which comes next?
6. Two old neighbours both get the new bit. How many bits apart are they now? Show `backwards`, then step through it.
7. Which number is copied last, and how far is its copy from 0?
8. How many copies are made in all for n bits?
9. Could you write the number at position i without the list before it? Show `formula`, then step through it. Why does only one digit of the result change?

## Traps

- **Counting up in plain binary.** Ask: "How many bits change from 1 to 2?" Let them run `five-bits`.
- **Copying the list in its original order.** This builds plain counting again. Ask what the two numbers at the join are. Let them run `five-bits`.
- **Shifting the wrong way in the formula.** Ask: "What does position 1 give?" Shifting left gives 3, two bits from 0. Let them run `six-bits`.

## Prerequisites

- Binary numbers, and what each place is worth.
- Setting a bit with OR, and comparing bits with XOR.
- Shifting a number left or right.
