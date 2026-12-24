## Pattern

Breadth-first search, one level at a time, with a running sum carried down.

## Key insight

An integer's weight is the number of depths from its own down to the deepest item. So add it to the total once at each of those depths, and the weights come out right without knowing the largest depth.

## Questions that lead there

1. Show `question`. Which integers weigh the most, and which weighs 1?
2. What do we need to know before we can weigh the 2? How could we find it?
3. How many times does that walk the list? Show `two-walks`, then step through it.
4. The 2 weighs 3. How else can you write 2 × 3, using only addition?
5. Suppose we write down every integer met so far, once at each depth. How many times is the 2 written? And the 3? Show `rows-counted`, then step through it.
6. What decides how many rows there are? Did we need to know it in advance?
7. How can you get a row's sum from the row above, without adding the old integers again?
8. So which two sums do we keep, and which one is never reset? Show `one-walk`, then step through it.
9. When should the loop stop: when no integers are left, or when no items are left? Show `empty-bottom`, then step through it.

## Traps

- **Weighing by depth from the top.** Ask: "Should the 5 at the bottom count more than the 1 at the top?" Let them run `skewed-chain`.
- **Looking only at integers for the deepest item.** Ask: "Can an empty list sit deeper than any integer?" Let them run `empty-deepest`.
- **Resetting the sum at each depth.** Then every integer counts once. Ask what happened to the 5 when the walk reached depth 2. Let them run `example-1`.
- **Stopping at a depth with no integers.** Ask: "Could there be an integer inside those lists?" Let them run `single-chain`.

## Prerequisites

- Telling an integer item apart from a list item.
- Going through a structure one level at a time.
