## Pattern

Matching brackets with a stack that holds what the closing bracket will need, here the pair's number.

## Key insight

A closing bracket belongs to the last opening bracket still waiting. Keep the waiting numbers on a stack, and the number it must repeat is always on top.

## Questions that lead there

1. Show `question`. Which brackets can you number the moment you read them, and which ones not yet?
2. You stand on a `)`. How would you find its partner by looking left? Show `walk-left`, then step through it.
3. In that run, which brackets does the last `)` walk past? Could any of them have been its partner?
4. Now take 50,000 opening brackets, then 50,000 closing ones. How long are the walks?
5. If you could remember only some of the brackets, which ones would you keep?
6. When a `)` comes, which of the waiting ones does it close? What do you need to know about it? Show `pile`, then step through it.
7. Pairs 3 and 2 have closed and a new pair opens. Which number does it get, and why not 3?
8. What if a pair got its number when it closes instead? Show `count-closings`, then step through it.

## Traps

- **Numbering pairs as they close.** Ask which pair closes last, and which number it should have. Let them run `nested-then-flat`.
- **Closing the first waiting pair instead of the last.** Ask which of two nested pairs must close first. Let them run `nested-two`.
- **Lowering the counter when a pair closes.** The next pair then gets a number already used. Let them run `three-flat`.
- **Copying the number just before the `)`.** That bracket may belong to a pair that is already closed. Let them run `nested-two`.

## Prerequisites

- Reading a string from left to right with a counter.
- A stack: adding and taking only at the top.
