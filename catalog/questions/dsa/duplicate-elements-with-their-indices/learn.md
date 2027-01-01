## Pattern

Grouping with a hash map: one pass puts each position into the list of the value it holds.

## Key insight

A position holds exactly one number, and that number says which list the position joins. So no value ever needs its own search through the list.

## Questions that lead there

1. Show `question`. Why does -2 get the first row, and why does 0 get none?
2. How would you find every position of one value? How would you do it for all of them? Show `scan`, then step through it.
3. In the finished grid, how many green cells does each column have? Why?
4. So when you stand at a position, which value's list does it belong to? Do you need to look at any other value?
5. What would you store, so that you can reach that list straight away?
6. Show `collect`, then step through it. What happens when a value is new, and when it was seen before?
7. Why is each list already in increasing order?
8. The pass is over. In what order does the map hold the values, and in what order must the rows go? Show `rows`, then step through it.
9. Which step costs the most when there are 100,000 different values?

## Traps

- **Returning the rows in the order the values were first seen.** Ask which row must come first. Let them run `first-seen-trap`.
- **Starting a value's list only when it comes back.** The first position is lost. Let them run `pair-only`.
- **Writing a row for a value that appears once.** Let them run `single-element`.
- **Sorting numbers as text in JavaScript.** A plain `sort()` puts -1 before -7. Let them run `negatives`.

## Prerequisites

- Lists and a single pass over them.
- What a hash map does: store something under a key and find it again by that key.
- Sorting a list of numbers.
