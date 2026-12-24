## Pattern

A recursive search over a list that gets shorter: combine two items into one, then ask the same question again.

## Key insight

One operator in any expression is used first. It takes two numbers and leaves one, so three numbers are left with the same question. Which numbers are combined first decides the brackets, so nobody has to list bracket shapes.

## Questions that lead there

1. Show `question`. What can you change to get a different result: the order of the cards, the operators, what else?
2. How would you be sure to try everything, with no cleverness at all? Show `five-shapes`, then step through it.
3. How many orders, operator choices and bracket shapes is that? What would five cards need?
4. In a finished expression, one operator is used first. How many numbers does it take, and how many does it leave?
5. So what question is left after it? Show `shorter-list` up to three numbers, then step to the end.
6. Where did the brackets on the right come from?
7. You can't tell which pair should go first. What do you do when a pair leads nowhere?
8. How many different results can two numbers make? Show `every-pair`, and step through the grid.
9. When is a list of two numbers finished, and where does the search go next?
10. Should 1 ÷ 5 be kept as a fraction? Show `keep-fractions`, then step through it.
11. What must the code check before it divides?

## Traps

- **Left to right only.** Ask whether `6 ÷ (1 − 3 ÷ 4)` can be written without working out 3 ÷ 4 first. Let them run `trap-left-to-right`.
- **Whole-number division.** Ask what `1 ÷ 5` gives if only the whole part is kept. Let them run `trap-integer-division`.
- **One way round only.** Ask how 10 and 2 can make both 8 and −8. Let them run `needs-reverse-order`.
- **Dividing by zero.** Ask what the first two cards of `example-2` can make. Which results is it safe to divide by?

## Prerequisites

- Recursion: a function that calls itself on a smaller input, and returns whether that worked.
- Trying a choice, and coming back to try the next one when it fails.
- Exact fractions, or comparing decimals with a small tolerance.
