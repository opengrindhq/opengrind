## Pattern

Running extremes: keep the few largest and few smallest values while reading the list once.

## Key insight

All values are positive, so the gap is widest with the two largest values in the first pair and the two smallest in the second. Any other choice can be traded to that one without shrinking the gap. One pass with four slots finds those values.

## Questions that lead there

1. Show `question`. What makes the first product large, and what makes the second one small?
2. Show `trade-up` at its first row. The second pair holds a 6 and the first holds a 3. What happens to each product if they trade?
3. The 1 is unused. Which value should it replace, and why? Show the next row.
4. When does no trade help any more? Show the last stage.
5. If the largest value appears twice, can both copies go into the same pair?
6. Sorting puts every value in order. How many of them do we read?
7. While reading the list once, what do you need to remember? Show `four-slots`, then step through it.
8. The 4 lands between the two lines. Why can it never be needed later?
9. Why must both checks run for every value, not just one of them?

## Traps

- **Taking the small pair from the front.** Ask: "Where does the smallest value sit in the list?" Let them run `front-pair-trap`.
- **Removing repeated values.** Ask whether two positions with the same value count as two choices. Let them run `repeated-maximum-trap`.
- **Starting the small slots at zero.** Ask which value could ever be below zero. Let them run `four-rising`.
- **Losing the old largest.** A new largest value must move the old one down, not erase it. Let them run `rising-run`.
- **Checking the small pair only when the big pair refused.** The first values can belong to both pairs. Let them run `four-rising`.

## Prerequisites

- Keeping a running maximum and minimum while looping.
- Multiplying two integers and subtracting one product from another.
