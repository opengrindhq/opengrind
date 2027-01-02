## Pattern

A fold from left to right: one pass that combines each item into a single value.

## Key insight

Everything before an operator comes to one digit. Keep that digit, join it with the next one, and never look back.

## Questions that lead there

1. Show `question`. What do `A`, `B` and `C` each do to two digits?
2. Which operator can you work out straight away, and why that one?
3. What would you write in place of those three characters? Show `shrink`, then step through it.
4. In each step, which characters were used, and which were only copied?
5. How much copying is that for a string of 99,999 characters?
6. Take the last operator in the string. What does it need to know about everything before it?
7. So what is the least you have to remember as you move along? Show `carry`, then step through it.
8. What should that value be before you reach any operator?
9. Would starting from the last digit give the same answer? Show `wrong-end`, then step through it.

## Traps

- **Starting from the right.** Ask which operator gets applied first. Let them run `direction-trap`.
- **Giving AND priority over OR.** Ask what the question says about the order. `direction-trap` catches this too.
- **Starting the value at 0.** Ask what a string with no operators should return. Let them run `example-3`.
- **Stopping one operator early.** Ask which position the last operator has. Let them run `example-1`.

## Prerequisites

- Reading a string by position.
- AND, OR and XOR on single bits.
