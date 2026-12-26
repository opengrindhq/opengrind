## Pattern

Sort two lists and match them in order, a greedy choice backed by an exchange argument.

## Key insight

Think of a pair's cost as a walk from a value to its partner. Two walks that cross can swap partners where they meet, and the total never goes up. So no walks need to cross: the smallest value takes the smallest partner, and so on up.

## Questions that lead there

1. Show `question`. What do you choose here, and what does each choice cost?
2. How many pairings are there for three values on each side? Show `every`, then step through it. What about ten values?
3. What if each value takes the nearest partner still free? Show `nearest`, then step through it.
4. The 0 ended up with a far partner. Which earlier pick caused that?
5. Show `swap` at its first stage. One walk starts below the other and ends above it. What must happen on the way?
6. If they swap partners at that point, what happens to the total? Show the second stage.
7. Can going straight to the new partner be longer? Show the last stage.
8. So take a pairing where no walks cross. Which partner does the smallest value have?
9. How do you find every pair quickly? Show `in-order`, then step through it.
10. The 7 is nearer to 8 than to 4. Why does it still take 4?

## Traps

- **Pairing in the order given.** Ask: "Does the input order say anything about which values are close?" Let them run `zip-trap`.
- **Always taking the nearest partner.** Ask: "What does that pick leave for the values that come later?" Let them run `greedy-trap`.
- **Sorting only one list.** Ask: "If only one list is in order, do the positions still match up?" Let them run `example-1`.
- **Dropping repeated values,** for example by putting a list in a set. Ask: "How many partners are there when two of them are 5?" Let them run `zeros-mixed`.
- **A 32-bit total.** Ask: "How large can the total get with four pairs at the limit?" Let them run `value-limits`.

## Prerequisites

- Sorting a list of numbers.
- The distance between two numbers as an absolute difference.
