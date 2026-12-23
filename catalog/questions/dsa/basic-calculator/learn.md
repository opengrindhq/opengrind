## Pattern

A stack of saved state: read an expression once, and set aside what stands in front of each group until the group ends.

## Key insight

A finished group is just one number. To add it, you need only the total and the sign that stood in front of it. Save both at the `(`, and use them at the matching `)`.

## Questions that lead there

1. Show `question`. What does the first minus apply to?
2. Forget the parentheses for a moment. For `10 - 4`, what do you need to keep while you read?
3. When do you know that a number has ended? Show `no-groups`, then step through it.
4. The string ends with a digit, and no operator follows it. When is that number added?
5. You reach a `(`. Do you know yet what the group is worth?
6. Once the group ends, it is one number. What do you need from before the `(` to add it?
7. So what do you save, and what do you start again with? Show `one-group`, then step through it.
8. Now put a group inside a group. Which one ends first, and whose saved pair is needed first? Show `nested`, then step through it.
9. `nested` starts with a minus and nothing before it. Did it need a special case?

## Traps

- **Saving the total but not the sign.** Ask what happens to the 2 and the 3 in `1-(2+3)`. Let them run `trap-group-sign`, then show the lost-sign picture and step through it.
- **Reading each digit as its own number.** Ask what the code holds after each character of 100. Let them run `multi-digit`.
- **Losing the last number.** No operator follows it. Let them run `single-digit`.
- **Keeping the old total inside the group.** A group starts its own count at 0. Let them run `trap-after-group`.

## Prerequisites

- A stack: you add and take only at the top.
- Reading a string one character at a time, and building a number digit by digit.
