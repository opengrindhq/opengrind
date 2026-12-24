## Pattern

Do the walk once, when the object is built, so that each call is a single fair draw.

## Key insight

A linked list has no length and no index. Copy its values into an array and every node fills exactly one slot, so a fair draw among the slots is a fair draw among the nodes.

## Questions that lead there

1. Show `question`. Which answers would be right for the first call? What should a thousand calls look like?
2. To draw fairly, what do you need to know about the list? How do you find it out? Show `count-walk`, then step through it.
3. How many nodes do 10,000 calls read when the list has 10,000? Which part of that work is the same every time?
4. The list never changes. What could the constructor keep so that a call never walks? Show `copy`, then step through it.
5. For three values, which indexes may you draw? Why is that fair to every node? Show `pick`, then step through it.
6. The list holds 0, 0, 0, 1, 0. How often should a call return 0? What if you kept only the different values?
7. Now suppose the list is too long to copy, and you don't know its length. You walk it once and keep one answer. How often should the second node take it over? And the third?
8. Show `shares`, one row at a time. Where do the fourth node's walks come from?
9. How would you code a chance of one in three? Show `one-walk`, then step through it.

## Traps

- **A range that runs past the end.** Ask which indexes exist for three values. Let them run `three-node-long-run`.
- **Leaving out the first node.** Ask whether the head can ever be the answer. Let them run `one-node-many-calls`.
- **Walking the list on every call.** Ask how many nodes 10,000 calls read. Let them run `max-random`.
- **Taking over on a coin flip.** In the single walk, ask what chance the third node should have. Go back to the picture of twelve walks, after three nodes. No test measures the exact chances, so they must reason it out.

## Prerequisites

- Walking a linked list and reading its values.
- Drawing a random integer in a range, and whether the range includes its ends.
- What it means for several outcomes to be equally likely.
