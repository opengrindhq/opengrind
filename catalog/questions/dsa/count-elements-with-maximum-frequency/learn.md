## Pattern

Count first, then read the answer off the counts.

## Key insight

The answer only needs the counts that match the largest one. Every value with that count adds its whole count, so you never need to pick a single winner.

## Questions that lead there

1. How many times does each value appear? How would you get that for every value at once?
2. Among those counts, which one is the largest?
3. How many values share that largest count? Does each of them add to the answer?
4. Does a value that appears four times count for one or for four?
5. What must you keep from the counts, and what can you throw away?

## Traps

- **Choosing one winner.** Ask: "Two values tie at the top. Which one do you keep?" Let them run `three-way-tie`.
- **Counting winners instead of occurrences.** Ask: "How much does one value that appears four times add?" Let them run `trap-distinct-count`.
- **Taking the largest value.** Ask: "Does the size of the value decide anything here?" Let them run `trap-largest-value`.

## Prerequisites

- Lists and a single loop over them.
- A map from a key to a count.
