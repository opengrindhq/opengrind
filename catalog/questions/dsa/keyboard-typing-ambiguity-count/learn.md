## Pattern

Split a string into blocks of equal neighbouring letters, count the choices in each block, and multiply them.

## Key insight

A block came from at least one letter and at most all of its letters, so it gives as many choices as its size. The choice in one block never limits another. So every original so far can take each choice of the next block, and the count is multiplied by that block's size.

## Questions that lead there

1. Show `question`. Why could `xyyz` have produced this string? Why couldn't `xxz`?
2. Where could a letter have been repeated by the keyboard? Can you split the string into blocks?
3. Look at `yyy` alone. How many letters could have been typed there? Why not 0?
4. Write the originals for `xx` alone. Now add `yyy`. What can each one turn into? Show `build-originals`, then step through it.
5. Can two different sets of choices ever give the same original? Why not?
6. What would writing them all out cost on 50,000 blocks of two letters?
7. Which one number do we need to carry from block to block? What is it before the first block, and why not 0?
8. How do you find where a block ends? Show `read-blocks`, then step through it. What ends the last block?
9. How big does the count get? Show `keep-small`. Why is it safe to take the modulus after every block?

## Traps

- **Joining equal letters that are apart.** Only neighbours make a block. Let them run `alternating`: counting each letter over the whole string gives 4, and the answer is 1.
- **Losing the last block.** Code that multiplies only when the letter changes never uses it. Let them run `long-tail`: it gives 1, and the answer is 9.
- **Adding the choices.** Each original so far takes every choice, so the sizes are multiplied. Let them run `example-1`: adding gives 2 + 3 + 1 = 6, which is right by luck. Then `pairs-small`: adding gives 6, and the answer is 8.
- **Leaving out the modulus.** Let them run `pairs-row`, where the full count has over 15,000 digits.

## Prerequisites

- Walking a string with two positions, one at the start of a block and one moving right.
- Counting pairs of choices by multiplying.
- Taking a number modulo another, to keep it small.
