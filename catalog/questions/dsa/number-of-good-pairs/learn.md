## Pattern

One pass over the list, with a count of each number already passed.

## Key insight

A position makes one pair with every earlier position that holds the same number. So its share of the pairs is the number of earlier copies, and a running count gives that without looking back.

## Questions that lead there

1. Show `question`. Which pairs of positions hold the same number, and how many are there?
2. How would you count them with no cleverness at all? Show `compare-all`, then step through it.
3. How many cells of the grid does one comparison settle?
4. Take the last 4. How many pairs does it make with positions before it?
5. Did you need to know where those earlier 4s are, or only how many?
6. What could you keep as you walk, so that one look gives that number?
7. Show `count-copies`, then step through it. When the look finds no copies, which cells does it rule out?
8. The row under the list holds each number's earlier copies. What do they add up to, and why?
9. Should you add the count before or after raising it? What would happen with a list of one number?

## Traps

- **Only neighbours.** Ask: "Must the two equal numbers sit side by side?" Let them run `far-apart-pair`.
- **Counting numbers, not pairs.** Ask: "How many pairs do five equal numbers make?" Let them run `all-equal-small`.
- **Raising the count first.** Ask: "Can a position pair with itself?" Let them run `single-element`.

## Prerequisites

- Lists, and a single pass over them.
- Reading and changing a count in a dictionary or map by its key.
