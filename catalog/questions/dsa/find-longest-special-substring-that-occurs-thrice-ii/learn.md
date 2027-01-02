## Pattern

Keep only the largest few: group the blocks of each letter, and keep just the three that can decide the answer.

## Key insight

A piece that fits in a letter's fourth longest block also fits in the three longer ones, and that is three copies already. So three blocks per letter are enough. Three copies can be split over them in only three ways, and each way gives one length to compare.

## Questions that lead there

1. Show `question`. How many places does `aa` start? And `aaa`?
2. How would you find the answer with no cleverness? Show `every-length`, then step through it.
3. How many times does that read the whole string when it has 500,000 letters?
4. Can a one-letter piece start in one block and end in another?
5. Say a letter has four blocks, and a piece fits in the shortest of them. Where else does it fit? How many copies is that without the shortest?
6. So how many blocks of each letter do we need to remember? Show `keep-three`, then step through it.
7. Take one block of five letters. How long can a piece be and still start three times inside it? How many letters have to be spare?
8. Now take two blocks, with two copies in the longer one and one copy in the other. What limits the length?
9. And with one copy in each of three blocks? Show `three-ways`, then step through it.
10. What should we return when every length comes out below 1?

## Traps

- **Looking only at the longest block.** Ask: "Can a copy from another block help?" Let them run `two-long-blocks`, where two copies in one block and one in the other win.
- **Leaving one spare letter for three copies.** Ask: "How many places does mmmm start in mmmmm?" Let them run `five-m`.
- **Forgetting that two copies need a spare letter.** Ask: "How many copies of aaa do two blocks of three hold?" Let them run `example-1`, where taking the second length as it is returns 3.
- **Keeping only different lengths.** Equal blocks each hold a copy of their own. Let them run `three-blocks-of-w`.
- **Mixing letters, or returning 0.** Ask what three blocks of three different letters have in common. Let them run `all-different`.

## Prerequisites

- Reading a string once, keeping where the current block starts and ends.
- Keeping the three largest values seen so far.
