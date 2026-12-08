## Pattern

Read a list in fixed-size chunks, where each chunk says what to do with the next one.

## Key insight

The pairs already come in the order the answer needs. Walk them once, and write each pair's copies as you reach it.

## Questions that lead there

1. Which number in each pair is the count, and which is the value? How do you know?
2. Take the first pair. What does the answer look like after it?
3. Now take the second pair. Where do its copies go?
4. If two pairs share a value, do their copies merge into one block? Why or why not?
5. How many numbers does the answer have, compared with the list?

## Traps

- **Merging equal values.** Ask: "If a value shows up in two pairs, where does each group of copies go?" Let them run `repeat-value-trap`.
- **Sorting the answer.** Ask whether the statement asks for any particular order. Let them run `typical-mix`.
- **Swapping the roles.** Ask which number is the count in a pair. Let them run `swap-roles-trap`.

## Prerequisites

- Indexing a list by position, and stepping through it with a loop.
- Building a list by appending to it.
