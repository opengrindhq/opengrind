## Pattern

Read an expression from left to right, and save the state needed to finish each group when it opens.

## Key insight

A group's value is combined with the total and the sign that came before it. Save both when the group opens, and combine them when it closes. Any number of open groups can be handled by a stack of those saved pairs.

## Questions that lead there

1. What does an opening bracket hide from you until it closes?
2. Which sign applies to everything inside a group?
3. When the group closes, what must you already know to combine it with what came before?
4. How many groups can be open at once, and what structure keeps them in order?

## Traps

- **Forgetting the sign in front of a group.** Ask what sign the 2 and 3 carry in `1-(2+3)`. Let them run `trap-group-sign`.
- **Reading each digit as its own number.** Ask what the string 100 stands for. Let them run `multi-digit`.

## Prerequisites

- Stacks, and popping the most recent item first.
- Reading a string one character at a time, and building up a number digit by digit.
