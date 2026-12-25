## Pattern

Counting choices one group at a time. When the option taken in one group never limits another, the options multiply.

## Key insight

Positions with the same value form a group, and a valid choice takes at most one of them. So a group of `c` positions gives `c + 1` options, and the options of all the groups multiply.

## Questions that lead there

1. Show `question`. Which sets of positions are valid choices here? Is taking nothing one of them?
2. Are the first 2 and the second 2 the same choice or two different ones?
3. Show `every-choice`, then step through it. Which columns get red under them, and what do they share?
4. What happens to the number of columns when the list gets one more position?
5. Take only the two 2s. What are the options, counting taking none?
6. How many options does a group of `c` positions give?
7. Does what you did with the 2s change what you can do with the 3?
8. Show `by-group`, then step through it. Before each of the last two steps, ask how many boxes will be tinted.
9. What does the answer look like if every value is different?
10. What if you put the values in a set and took or left each one? Show `one-copy`, then step through it.
11. The answer can be huge. When should you take the modulus?

## Traps

- **Treating equal values as one.** Ask: "If ten 1s are in the list, from how many positions can you pick a 1?" Let them run `ten-ones`.
- **Forgetting the option of taking none.** Ask: "A group has one position. What are its options?" Without the `+ 1` the answer comes out as 1. Let them run `single-element`.
- **Taking the modulus too late.** Ask: "How big is the product after 64 different values?" In C++ and Java a 64-bit product overflows. Let them run `sixty-four-distinct`. In JavaScript the product turns into Infinity later, and `all-distinct-large` catches it.

## Prerequisites

- Counting with a hash map.
- Taking a modulus after each multiplication.
- Why options multiply when one never limits another.
