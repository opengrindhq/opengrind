## Pattern

Frequency counting: count how often each value appears, then use the counts to decide what to add.

## Key insight

You can't tell if a value is unique when you first read it, because a copy may come later. After one full pass its count is final, and one look at that count settles the value.

## Questions that lead there

1. Show `question`. How would you check whether the first number is unique?
2. Do that for every number. Show `look-for-copy`, then step through it.
3. Why does a unique value need its whole row read, when a repeated one can stop early?
4. Several copies of the same value each went looking. Did the later ones tell us anything new?
5. So what one fact about each value decides whether it is added?
6. Can one pass collect that fact for all the values?
7. Show `count-then-add` and step through the first pass. Why can't we add a value as soon as its count is 1?
8. All the counts are final. Which values go into the total? Step through the second pass.
9. Could we keep only a total, and take a value back out when it repeats? Show `third-copy`, then step through it.

## Traps

- **Adding each different value once.** Ask whether a value that appears twice should be added at all. Let them run `pair-trap`.
- **Taking a value back out on every repeat.** Ask what the total does on a third copy. Let them run `triple-trap`.
- **Checking only the neighbours.** Ask what happens when the other copy is far away. Let them run `zig-zag`.
- **Comparing a number with itself.** Ask what the check finds when it reaches its own position. Let them run `example-3`.

## Prerequisites

- Looping over a list and keeping a running total.
- A hash map from a value to a number.
