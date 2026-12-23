## Pattern

Sliding window with a count for each kind: the longest stretch of neighbours that holds at most two different values.

## Key insight

When a third kind comes in, drop trees from the left only until one kind is used up. A start that has been dropped can never work again, because adding trees never takes a kind away.

## Questions that lead there

1. Show `question`. Without the baskets, what are we looking for in this row?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it.
3. When a walk meets a third kind, why is there no need to look further from that start?
4. How many steps is that for 100,000 trees of one kind? Which trees are passed again and again?
5. A third kind has just come in. Which trees must go, and which can stay? Show `make-room`, then step through it.
6. After the first drop, why are there still three kinds? What do you need to keep to know that?
7. When a count reaches zero, what must happen to that kind?
8. Could a start that was dropped ever be worth trying again? Show `window`, then step through it.
9. How many times can one tree enter the window, and how many times can it leave?

## Traps

- **Starting again at the third kind.** The trees just before it may still belong to a longer run. Let them run `restart-trap`.
- **Keeping only the tree just before the third kind.** A whole block of that kind can stay. Let them run `long-previous-block`.
- **Walking from the first tree only.** The best walk may start later. Let them run `late-start`.
- **Leaving a kind in the map with a count of zero.** The map's size then says three when the window holds two, so too many trees are dropped. Let them run `best-inside`.

## Prerequisites

- Counting items with a map.
- Moving two positions through a list.
- Keeping the best value seen so far.
