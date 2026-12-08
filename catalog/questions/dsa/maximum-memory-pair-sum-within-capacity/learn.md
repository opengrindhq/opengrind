## Pattern

A sweep over two sorted lists, then one count of the choices that tie at the best total.

## Key insight

With the downloads in order, the best game that still fits only moves toward smaller games. So one index can walk the games once. That pass finds the best total, and a second pass counts how many choices reach it.

## Questions that lead there

1. Write the brute force for one download and every game. How many checks is that at the limits?
2. For one download, which game fits best? How does that change as the download gets bigger?
3. If you sort the downloads, what happens to the largest fitting game as you move through them?
4. Once you know the best total, how do you find every choice that reaches it?
5. Can a lone item ever compete with a pair? Where does it fit into the search?

## Traps

- **Dropping the lone items.** Ask whether one item alone can ever be the best choice. Let them run `single-beats-pairs`.
- **Counting distinct sizes.** Ask whether two entries of the same size are one item. Let them run `duplicate-pairs-trap`.
- **Forgetting ties with a lone item.** Ask whether a single item can reach the same total as a pair. Let them run `single-ties-pair`.
- **No item fits.** Ask what the answer is when no choice is valid. Let them run `nothing-fits`.

## Prerequisites

- Sorting a list and scanning it in order.
- Counting with a map or dictionary.
