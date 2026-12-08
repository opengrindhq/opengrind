## Pattern

Count the items first, then write them out in the order you were given.

## Key insight

Each letter of `order` can be written as one block, repeated as many times as it appears in `s`. Counting first means no sorting is needed. The letters not in `order` can simply follow.

## Questions that lead there

1. Each letter may appear many times in `s`. What would you need to know about each letter before you write anything?
2. How do you keep track of how many times each letter appears?
3. Once you have the counts, which letter do you write first, and how many times?
4. Where do the letters that are not in `order` belong?
5. Could you skip the counting by sorting instead? What would sorting cost?

## Traps

- **Reading the order backwards.** Ask which letter of the order string must come first in the answer. Let them run `typical-mixed`.
- **Repeated letters.** Ask how many a's the answer needs when the text has two of them. Let them run `duplicates-once-slip`.
- **Losing letters not in order.** Ask how long the answer must be, and what happens to a letter that order never mentions. Let them run `trap-absent-front`.

## Prerequisites

- Counting letters or items with a table.
- Writing out a repeated letter or item in one step.
