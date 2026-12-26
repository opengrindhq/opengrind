## Pattern

A stack: put each letter on a pile, and take a block off the moment its last letter lands, in one pass from left to right.

## Key insight

Three letters `a`, `b`, `c` side by side are always one block, so taking them out undoes one insertion. Reading from the left, a block can only become whole on the letter just read. So the top three letters of the pile are all you need to check.

## Questions that lead there

1. Show `question`. Which three letters here were inserted last? How can you tell?
2. Could those three letters come from two different blocks? What does taking them out undo?
3. What do the letters around them do once they are gone? Show `passes`, then step through it.
4. Letters are left, but no `a`, `b`, `c` stand side by side. Why is the answer already settled?
5. How many passes would a word of 20,000 letters need, if each block sits inside the next?
6. Now read only once, and keep the letters that still wait. A new letter lands: where could a finished block be?
7. What is on top again once a block comes off? Show `pile`, then step through it.
8. The pile holds one of each letter. Is that a block? Show `wrong-order`, then step through it.
9. Could three counts do the same job? Show `only-counting`, then step through it.

## Traps

- **Taking out only one block, or making only one pass.** Ask: "After a block is gone, can other letters come together?" Let them run `block-inside-block`.
- **Checking the top three in any order.** Ask: "Does it matter which letter is at the bottom?" Let them run `starts-with-c`.
- **Only counting letters.** Ask: "Where is the block that was inserted last?" Let them run `counts-only`.
- **Looking three deep in a short pile.** Ask what the code does on its very first letter. Let them run `lone-c`.
- **Ignoring what is left over.** Ask: "What should the pile look like at the end?" Let them run `stray-tail`.
- **Rereading the word for every block.** Ask how many passes blocks inside blocks need. Let them run `nested-large`.

## Prerequisites

- Strings and one pass over their letters.
- A list you can add to and take from at one end.
