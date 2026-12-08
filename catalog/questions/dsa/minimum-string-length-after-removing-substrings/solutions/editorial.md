## Remove and rescan

Find the first AB or CD, delete it, and search again from the start. A deletion can bring two letters together, which can form a new pair, so each search begins over. Stop when neither pair is left.

Each deletion costs a full search, and there can be up to 50 deletions for 100 letters. That is O(n²) time and O(n) space. At this size it is fast enough, but most of the work is repeated.

## Stack of kept letters

Read the letters left to right and keep them on a stack. When a new letter makes AB or CD with the top of the stack, pop the top and drop the new letter. Otherwise push the new letter.

A new pair can only form with the letter now on top, because the letters below it are the ones kept before. So one pass finds every removal. Each letter is pushed or popped once: O(n) time and O(n) space.

Pairs cannot overlap, so the order of removals does not change the final length.

On `XABCDY`:

| Letter | Stack before | Action | Stack after |
|---|---|---|---|
| X | (empty) | push | X |
| A | X | push | X A |
| B | X A | A and B make AB: pop | X |
| C | X | push | X C |
| D | X C | C and D make CD: pop | X |
| Y | X | push | X Y |

The stack holds two letters, so the answer is 2.
