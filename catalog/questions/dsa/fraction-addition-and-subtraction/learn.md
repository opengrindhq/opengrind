## Pattern

Combine the values one at a time into a single running total, and reduce it after every step.

## Key insight

A total is a fraction too. Add the next fraction to it by cutting both into boxes of one size. Then divide the top and the bottom by the largest number that divides both. The value stays the same and the numbers stay small.

## Questions that lead there

1. Show `question`. Where does each fraction start and end, and which sign belongs to it?
2. How would you add 5/6 and 1/4 by hand? Why can't you just add the tops?
3. How could you cut both into boxes of one size? Show `same-boxes`, then step through it.
4. How big could the bottom get if you multiplied ten bottoms together and reduced only at the end?
5. You have 26 boxes, and 24 make a whole. How could you count them with smaller numbers? Show `columns`, then step through it.
6. Which number should you divide the top and the bottom by, so that nothing more can be divided out?
7. What does the total start as? Show `walk`, then step through it. Ask for the next total before each step.
8. How would you find the largest number that divides both 64 and 48? Must it also divide the 16 left over?
9. How do you turn taking a fraction away into adding one? Show `signs`, then step through it.
10. In the last step of `signs` the top is 0. Why does it come out as 0/1?

## Traps

- **Losing the minus sign.** Ask what happens to the fraction after the minus. Let them run `trap-minus`.
- **Never reducing the total.** Ask whether 4/4 can be written with smaller numbers. Let them run `trap-unreduced`.
- **Writing an integer without its bottom.** Ask what the answer looks like when the total is 2. Let them run `whole-result`.

## Prerequisites

- What the top and the bottom of a fraction mean.
- Splitting a string into signs and numbers.
- Integer division and remainders.
