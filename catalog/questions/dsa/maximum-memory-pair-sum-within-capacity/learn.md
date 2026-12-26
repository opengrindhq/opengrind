## Pattern

Sort two lists, sweep them once with a pointer in each, then count the choices that reach the best total with a table of sizes.

## Key insight

Each download needs only the largest game that still fits. Take the downloads from smallest to largest, and a game too big for one is too big for every later one. So the pointer in the games only moves down, and one sweep finds the best total.

## Questions that lead there

1. Show `question`. What are the three shapes a choice can have?
2. How would you find the best total with no cleverness? Show `every-choice`, then step through it.
3. How many pairs is that with 100,000 downloads and 100,000 games?
4. Take one download. Which game would you want with it, and why never a smaller one?
5. A game is too big for this download. Could a larger download use it?
6. So in what order would you take the downloads? Show `sweep`, then step through it.
7. Why does the sweep begin with a best that is not 0?
8. Now you know the best total. What size of game does one download need to reach it?
9. How can you know at once how many games have that size? Show `drop-and-count`, then step through it.
10. What if we never looked at an item alone? Show `pairs-only`, and step through it.

## Traps

- **Trying pairs only.** Ask whether one item alone can ever be the best choice. Let them run `single-beats-pairs`.
- **Counting each size once.** Ask whether two items of the same size are one item. Let them run `duplicate-pairs-trap`.
- **Leaving items alone out of the count.** Ask whether one item can reach the same total as a pair. Let them run `single-ties-pair`.
- **Forgetting to sort the games.** Ask why the pointer can start on the last game. Let them run `example-1`.

## Prerequisites

- Sorting a list and going through it in order.
- Counting how often each value occurs with a hash map.
