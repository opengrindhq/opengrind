## Pattern

Keep early values in an array, each at the position of its id. A pointer marks the next id to go out, and it only moves forward.

## Key insight

The ids are exactly 1 to n, so an id tells you where its value belongs, with no sorting. Only the slot at the next id decides whether anything can go out. When it is filled, every filled slot after it goes out too, up to the first empty one.

## Questions that lead there

1. Show `question`. Id 2 arrives first. What should that insert return, and why?
2. Then id 1 arrives. What should come back now? Why two values?
3. Suppose you sort everything you have on each insert. Show `sort-again`, then step through it. On the last insert, how many pairs are sorted, and how many are new?
4. The ids are the numbers from 1 to n. Where could a value wait so that no sorting is needed?
5. Which single id decides whether anything can go out? What do you need to remember to know it?
6. Show `wait-in-place`, then step through it. Why does `next_id` stay still on the first insert? Where does it stop on the second?
7. Ids 2 to 6 are waiting, and id 1 arrives. Before you look, how many values go out? Show `whole-run`, then step through it.
8. What makes the loop stop on the last pass? What would go wrong if it only checked for an empty slot?
9. What if a stream handed out only the value that just arrived? Show `lost-values`, and stop before the last step. What should that insert return?
10. What if it returned everything that has gone out so far? Show `repeated-values`, then step through it. Which values are wrong, and on which call does it start?
11. Over all n inserts, how many times can the pointer move? So what does one insert cost on average?

## Traps

- **Handing out only one value.** Ask: "Ids 2 to 6 came early. When id 1 comes, how many values go out?" Let them run `gap-then-flood`.
- **Returning values again.** Ask: "Should a value that went out on an earlier call come back on this one?" Let them run `increasing-run`.
- **Reading past the last slot.** Ask: "Every value has gone out. Where is the pointer now?" Let them run `example-3` in Python without the bounds check: with one value, the pointer is past the end after the first insert, and the read raises an error.

## Prerequisites

- An array read by position, and a class that keeps its state between calls.
- A loop with two conditions, where the order of the checks matters.
