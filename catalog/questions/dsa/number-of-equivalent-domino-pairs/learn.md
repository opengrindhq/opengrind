## Pattern

Give items that should match the same key, then count each key in one pass.

## Key insight

Written smaller number first, matching dominoes look the same. So each domino adds as many pairs as there are earlier dominoes with its form, and one count per form gives that without looking back.

## Questions that lead there

1. Show `question`. Which dominoes match, and how many pairs is that?
2. How would you count the pairs with no cleverness at all? Show `compare-all`, then step through it.
3. How many cells of the grid does one comparison settle? How many cells are there for 40,000 dominoes?
4. Two matching dominoes can be written differently. What about them is always the same?
5. How could you write every domino so that matching ones look the same?
6. Once they do, what do you need to know about the earlier dominoes: where they are, or how many?
7. Show `count-forms`, then step through it. When a form has no count yet, which cells does that rule out?
8. The bottom line under the dominoes holds what each one added. What do those numbers add up to, and why?
9. How many different forms can there be with numbers from 1 to 9? What does that say about the space?

## Traps

- **Ignoring the turn.** Ask: "Do 2, 1 and 1, 2 get the same key?" Let them run `turned-pair`.
- **Only looking next door.** Ask: "Must matching dominoes sit side by side?" Let them run `neighbours-only`.
- **Using the sum as the key.** Ask: "Do 2, 3 and 1, 4 match?" Let them run `all-distinct`.
- **Raising the count first.** Ask: "Can a domino pair with itself?" Let them run `one-domino`.

## Prerequisites

- Lists, and a single pass over them.
- Reading and changing a count in a dictionary or an array.
