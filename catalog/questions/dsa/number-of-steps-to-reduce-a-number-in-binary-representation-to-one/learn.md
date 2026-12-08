## Pattern

Work out the steps from the least significant bit toward the most significant one, tracking the carry from each add-one step.

## Key insight

Adding 1 to an odd number changes only the trailing ones and the first zero. So the effect of each digit depends on its value and on one carry bit from the right. You can count the steps without building the number.

## Questions that lead there

1. Pick a short string and list every number on the way to 1. Which steps add 1, and why?
2. Halving drops the last digit. What does that tell you about reading the digits in order?
3. When you add 1 to an odd number, which digits change? Where does the change stop?
4. A digit that becomes 2 after a carry is even. How many halvings does it need?
5. What is left over at the leading digit when the carry is still 1?

## Traps

- **Forgetting the final carry.** Ask: what is still owed when the carry reaches the top? Let them run `binary-eleven`.
- **Counting a 2 as odd.** Ask whether that digit is even or odd when it becomes 2. Let them run `binary-twenty-three`.

## Prerequisites

- Binary digits and what halving does to them.
- Adding 1 to a binary number, including carries.
