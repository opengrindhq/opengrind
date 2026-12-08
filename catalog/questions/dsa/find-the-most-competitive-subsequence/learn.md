## Pattern

Build the answer one value at a time, and let a new value remove earlier picks that it beats.

## Key insight

A bigger value sitting right before a smaller one loses, as long as enough values remain to fill the answer to length k. Giving it up puts the smaller value earlier, and that wins at the first place the two lists differ.

## Questions that lead there

1. Which positions can the first answer value come from? Where is the last spot it can use?
2. If you pick a value early, how many values must still follow it?
3. Suppose a number is larger than the one after it. Which list is more competitive if you keep the larger one?
4. When can you give up the larger number safely? What must still be true about the values left?
5. What do you need to remember as you move from left to right?
6. What does a new value do to the picks you already kept?

## Traps

- **Dropping picks without checking room.** Ask: "How many values must you still keep after this point?" Let them run `budget-trap`.
- **Taking the last of equal smallest values.** Ask which copy leaves more values behind it. Let them run `tie-trap`.

## Prerequisites

- Lists and a single pass over them.
- Comparing two lists from the left, one place at a time.
