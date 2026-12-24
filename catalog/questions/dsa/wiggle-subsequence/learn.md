## Pattern

Greedy: walk the list once, and keep a value only where the direction changes.

## Key insight

A climb gives a zigzag only one rise, however long the climb is, and its highest value is the best place to end. A fall works the same way with its lowest value. So the answer is 1, plus one for each climb or fall. Equal neighbours are neither, so they add nothing.

## Questions that lead there

1. Show `question`. Which steps go up, which go down, and which go nowhere?
2. Every zigzag ends at some value. What must you know about it to add one more value?
3. A new value is bigger than an earlier one. Which zigzags ending at the earlier one can it join?
4. Show `ending-here`, then step through it. Why does a rise read `down`, and a fall read `up`?
5. How many pairs of values does that compare for 1,000 values?
6. Look at 4, 7, 9 at the start. Can a zigzag use both rises? Would you rather end at 7 or at 9, and why?
7. So what does a step to the next value change when it goes the same way as before? What about when it turns?
8. Show `turns`, then step through it. Before each step, ask whether the value before it stays.
9. What should a flat step do to the two lengths?

## Traps

- **Counting equal neighbours as a turn.** Ask: "Can a zigzag keep both values of a flat pair?" Let them run `flat-trap`, then show the picture of the wrong idea and step through it.
- **Assuming the first step goes up.** Ask: "What if the list starts by rising, and the count never starts?" Let them run `rising-start`.
- **Returning only the length that ends with a rise.** Ask which way the last step of the best zigzag goes. Let them run `example-1`, which ends with a fall.

## Prerequisites

- Comparing neighbouring values in a list.
- Keeping a running count with one or two variables.
