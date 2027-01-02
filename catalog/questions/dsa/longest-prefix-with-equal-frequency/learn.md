## Pattern

One pass that keeps a count for each value, and a second map that says how many values share each count.

## Key insight

A good prefix has one of two shapes. Either one value appears once and all the others appear equally often, or one value appears exactly one more time than all the others. How many values have each count is enough to check both.

## Questions that lead there

1. Show `question`. Take the first five numbers. Which one would you delete, and what is left?
2. How would you check one prefix with no cleverness at all? Show `every-drop`, then step through it.
3. Does it matter which copy of a 4 you delete? So how many tries does one prefix need?
4. The first four numbers fail. Why can't you stop there?
5. When a new number joins, how many counts change?
6. Say a deletion worked, and every value left appears twice. How often could the deleted value have appeared before?
7. So what two shapes can a good prefix have? Which one is the first five numbers here?
8. To check a shape, do you need to know which values have which count, or only how many?
9. One value appears once and three values appear twice. How many numbers is that? What does it tell you if the prefix has exactly that many?
10. Show `two-sums`, then step through it. At the sixth number, what do the two sums give, and why does that settle it?
11. What does the prefix look like when the largest count is 1? Which numbers can you delete?

## Traps

- **Only the lone value.** Ask: "Could a value that appears many times be the one to lose a copy?" Let them run `trap-top`.
- **Stopping at the first prefix that fails.** Ask: "Can one more number repair a bad prefix?" Let them run `example-1`.
- **Forgetting the other values.** One value has the largest count, but the others must sit exactly one below it. Ask: "What do the others look like after the deletion?" Let them run `mixed-counts`.
- **Needing a second value.** Ask: "What if the prefix is one value repeated?" Let them run `all-equal-run`.

## Prerequisites

- Counting values with a dictionary or map.
- A single pass that updates its counts as it goes.
