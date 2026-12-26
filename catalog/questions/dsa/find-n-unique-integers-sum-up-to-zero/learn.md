## Pattern

Build the answer directly: add parts that each keep the rule true, so the whole list keeps it too.

## Key insight

A number and its opposite add up to 0. So each pair fills two places and leaves the total at 0. Each pair uses a new number, so nothing repeats. An odd count leaves one place over, and 0 fills it: it adds nothing, and no pair contains it.

## Questions that lead there

1. Show `question`. How many places must we fill, and what must the total be?
2. How would you find a list with no cleverness at all? How many choices would you try for `n = 20`?
3. Does it matter which valid list you return? So do you need to search?
4. Put 1 in the first place. Which number brings the total straight back to 0?
5. Two more places are empty. Can you do the same again without repeating a value? Show `walk`, then step through it.
6. How many places does each step fill? What does that mean for 7 places? Let them count on paper.
7. The total is already 0 and one place is empty. What must the last value add?
8. Is 0 still unused at that point? Show `odd`, and watch the middle of the number line.
9. What if we put a copy of 1 there? Before the last step of `copy`, say which rules will break.
10. What does your code return for `n = 1`?

## Traps

- **Leaving the last place empty.** Ask how many values the list has when n is odd. Let them run `seven-values`.
- **Filling the last place with a copy.** Ask whether every value is still different, and what the total is now. Let them run `three-values`.
- **Adding 0 every time.** For an even n the list is one value too long. Ask how many values the pairs gave. Let them run `two-values`.
- **Stopping one pair early.** A loop that ends before half of n leaves two places empty. Ask for the last k the loop uses. Let them run `four-values`.

## Prerequisites

- Negative numbers, and how a number and its opposite cancel.
- Adding to a list in a loop.
- Dividing by 2 and rounding down, and testing whether a number is odd.
