## Pattern

Group a string into blocks of one repeated letter, then count from the block lengths.

## Key insight

A special palindrome is a stretch inside one block, or a one-letter block with the same letter on both sides. A block of length `L` holds `L × (L - 1) / 2` of the first kind. A middle adds the shorter of its two neighbours.

## Questions that lead there

1. Show `question`. Which substrings here count? Is there one rule that covers both kinds?
2. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings do 10,000 letters have?
4. What is every special palindrome made of? Show `blocks`, then step through it.
5. A block holds three equal letters. How many substrings of two or more letters are inside it? What about `L` letters?
6. Show `inside-blocks`, then step through it. Why does a whole group of cells fill at once?
7. Now one letter in the middle is different. How long is the block it sits in?
8. What must be true of the blocks on its two sides? How far can the palindrome grow?
9. Show `middles`, then step through it. Why does each of the last two middles add nothing?
10. Could any substring be counted twice?

## Traps

- **Adding only the left block.** Ask what the last letter on the left pairs with on the right. Let them run `left-run-trap`.
- **Letting a longer block be the middle.** Ask how many letters may differ. Let them run `paired`.
- **Not comparing the two neighbours.** Any single letter then looks like a middle. Let them run `example-3`.
- **Adding `L` for a block of length `L`.** Ask how many substrings of two or more letters sit in a pair of equal letters. Let them run `two-letters`.
- **Counting every palindrome.** A palindrome such as abba reads the same both ways, but two letters in its middle differ from the ends. Let them run `paired`.

## Prerequisites

- One pass over a string, comparing each letter with the one before it.
- Counting the pairs in a group of `L` items.
