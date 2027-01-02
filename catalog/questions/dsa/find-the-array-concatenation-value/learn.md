## Pattern

Two pointers from opposite ends, where each step uses up one number from each side.

## Key insight

Removing the two ends leaves the rest in the same order. So the next pair is always one place further in from each side, and nothing has to be removed.

## Questions that lead there

1. Show `question`. Which two numbers are joined first, and what do they make?
2. What does joining do to the digits? Is 6 joined with 90 the same as 90 joined with 6?
3. How would you follow the rules exactly as written? Show `remove-ends`, then step through it.
4. Look at the pink numbers. What happened to them when the front number was taken out?
5. Their places changed. Did their order change?
6. So where in the original list is the next pair? And the one after that?
7. What is the least you need to remember to find the next pair? Show `walk`, then step through it.
8. What happens when `left` and `right` meet on one number? When does that happen? Show `lost-middle`.
9. How large can one joined value get? How large can the total get?

## Traps

- **Forgetting the middle number.** With an odd count, one number has no partner. Let them run `three-items`, where the 2 goes missing.
- **Joining the middle with itself.** A loop that also runs when the two sides meet adds 88 for a single 8. Let them run `example-2`.
- **Joining back first.** The first number's digits go in front. Let them run `example-1`.
- **Multiplying the first number by 10.** That only makes room for one digit. Let them run `example-1`, where 90 needs two.
- **A 32-bit total.** One joined value fits, but 500 of them don't. Let them run `all-maximum` in Java or C++.

## Prerequisites

- Arrays and positions counted from 0.
- Turning a number into text and back.
