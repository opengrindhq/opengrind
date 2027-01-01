## Pattern

Read a string from left to right, one part at a time, and add each part to a total kept in a hash map.

## Key insight

Each name that is read already says which total it belongs to. So one pass over a side gives the totals of all its elements.

## Questions that lead there

1. Show `question`. How many atoms of `H` are on the left? And on the right?
2. In `2H2O`, what does the 2 in front apply to? How many atoms of `O` is that?
3. How would you check the whole equation by hand? Show `each-element`, then step through it.
4. How many times did we read each entry? What if there were thousands of elements?
5. When you read an entry for `O`, what do you already know about it? What could you do with it right away?
6. Show `one-pass`, then step through it. Before the last step, ask what happens to the `O` total on the right.
7. How do you know where a name ends? Show `name-ends`, then step through it.
8. What if code used the number in front only for the first element? Show `first-only`, then step through it.
9. Both sides are read. What exactly must match?

## Traps

- **Using the coefficient only once.** Ask: "How many `O` atoms are in two molecules of `H2O`?" Let them run `coefficient-trap`.
- **Skipping the lowercase letters.** `Co` becomes `C`. Ask how `Co` and `CO` differ. Let them run `example-4`.
- **Setting a total where it should be added to.** Ask what happens when `O` comes up in a second molecule. Let them run `example-3`.
- **Reading one digit of a longer number.** Ask how many `H` atoms one molecule of `C10H22` has. Let them run `alkane-combustion`.
- **Checking only the left side's elements.** Ask what happens to an element found only on the right. Let them run `largest-count-extra-atom`.

## Prerequisites

- Walking through a string with an index.
- Hash maps: adding to the value kept under a key.
