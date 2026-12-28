## Pattern

Read an expression once and split it into terms. Only the newest term stays open, until a plus or minus ends it.

## Key insight

A multiply or divide changes only the term it stands in. Once a plus or minus starts a new term, nothing can reach the old one. So finished terms go into one total, and only the open term is kept apart, with its sign beside it.

## Questions that lead there

1. Show `question`. Which operator comes after the fourth one? Which operators have to be done first?
2. What happens if you apply each operator as you reach it? Show `left-to-right`, then step through it. Which step is the first wrong one?
3. When the * after the 5 arrives, which part of what you have read should it change?
4. So where would you cut the expression into parts that you can simply add up? Which sign goes with each part?
5. You have read 9 * 8 / 7 and then a +. Can the 10 still change?
6. How little do you need to keep while you read on? Show `total-and-term`, then step through it.
7. The 5 has a minus in front of it. Why isn't it subtracted when it is read?
8. What is 20 / 3 rounded down? What is -20 / 3 rounded down? So where should the minus be kept?
9. The numbers run out. What is still not in the total?

## Traps

- **Strictly left to right.** Ask which operator has the first claim on the number after a minus. Let them run `eight`.
- **Putting the minus inside the term.** In Python and JavaScript the division then rounds a negative number down, one too far. Let them run `nine`.
- **Keeping the fractions and rounding down once at the end.** Each division rounds down at once. Let them run `nine`.
- **Forgetting the last term.** It is still open when the numbers run out. Let them run `three`.
- **Counting the cycle from the number.** The first operator is always a multiply, whatever n is. Let them run `seven`.

## Prerequisites

- A loop that counts down.
- The remainder, to repeat a cycle of four.
- Integer division, and what rounding down does to a negative number.
