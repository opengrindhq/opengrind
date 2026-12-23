## Pattern

Build a random order one position at a time. Each position gets an even pick from the values not placed yet, and one swap keeps those values together at the front.

## Key insight

An order is fair when every position gets an even choice among the values left. The values left can sit in any order, so the one that was in the way can move into the free spot. That turns each draw into a single swap.

## Questions that lead there

1. Show `question`. What must `reset` return, and what may `shuffle` return?
2. How many orders do three values have? What chance should each one get?
3. If you drew names from a hat, why would the order be fair?
4. Show `draws`, then step through it. How many values can each draw choose from?
5. What did the brace mark, and does the order inside the pool matter?
6. So which value could close the gap with one move?
7. The pool shrinks as the answer grows. How could both share one array?
8. Show `fill-from-end`, then step through it. Why is the value at position `i` final after its step?
9. Why does each row of the grid have one fewer choice than the row below it?
10. What does `reset` need that a shuffle must not touch? Show `every-call`, then step through it.

## Traps

- **Picking from the whole array every time.** Ask how many runs of picks three values have, and whether six orders can share them evenly. Let them run `even-three`.
- **One swap is enough.** Ask which orders one swap can reach from three values. Let them run `fair-three`.
- **Never picking the position itself.** Ask whether the last value can stay where it is. With three values, only two of the six orders can then come out. Let them run `fair-three`.
- **Reset returning the shuffled array.** Ask which copy the shuffle changed. Let them run `reset-after-shuffle`.

## Prerequisites

- Arrays, and swapping two positions.
- Picking a random position in a range.
- Copying a list, so a change to one copy leaves the other alone.
