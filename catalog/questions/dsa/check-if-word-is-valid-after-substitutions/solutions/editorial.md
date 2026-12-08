## Remove blocks in passes

Keep deleting every abc until none is left. If the word ends up empty, it was valid. Each pass is a full scan, and a block nested several levels deep is only exposed once the blocks inside it are gone. So a word of length n can need about n / 3 passes. That makes O(n^2) time, with O(n) space for the rebuilt strings.

## Read with a stack

Read the letters from left to right and push each one onto a stack. Whenever the top three entries read a, b and c, pop them. A block closes on its c, and anything inside it was popped earlier, so the top three entries are the block exactly when it is there. One pass is enough. The word is valid exactly when the stack is empty at the end. O(n) time, O(n) space.

## Walkthrough

Take ababcc. Push a, b, a and b, so the stack reads a b a b. Push c: the top three are a, b, c, so pop them and the stack reads a b. Push c: the stack reads a b c, so pop it. The stack is empty, so the word is valid. It was built by starting from abc and inserting another abc after its first two letters.
