## Pattern

Count the letters first, then write them out in the sequence you were given. This is counting sort with a custom order.

## Key insight

`order` already says which letter comes next. The only thing missing is how many copies to write. So one pass of counting replaces the sort, and the letters that `order` doesn't have go at the end.

## Questions that lead there

1. Show `question`. Which letters of `s` have a rule to follow, and which don't?
2. An ordinary sort only knows the alphabet. How could you tell it about the custom sequence?
3. What number would you give a letter that `order` doesn't have? Show `rank`, then step through it.
4. Look at the last step. In what sequence did the blocks come out? Where have you seen that sequence before?
5. So what did the sort work out that you didn't already know?
6. What is the one thing `order` can't tell you? Show `count`, then step through it.
7. The rows are full. How do you get the answer from them? Show `write`, then step through it.
8. What gets written for a letter of `order` that `s` never uses?
9. What is the cost now, and how many counts can there be?

## Traps

- **Reading the order backwards.** Ask which letter of the order string must come first in the answer. Let them run `typical-mixed`.
- **Writing each letter once.** Ask how many a's the answer needs when the text has two of them. Let them run `duplicates-once-slip`.
- **Losing the letters not in order.** Ask how long the answer must be, and what happens to a letter that the order string doesn't have. Let them run `trap-absent-front`.

## Prerequisites

- Counting letters with a hash map, or with an array of 26 counts.
- Sorting a list by a key.
