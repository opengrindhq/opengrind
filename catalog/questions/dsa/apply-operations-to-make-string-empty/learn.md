## Pattern

Count each letter in one pass, then use the counts to pick positions in a second pass.

## Key insight

Each round takes one copy of a letter, always the earliest. So a letter's copy number is the round that deletes it. The letters left for the final round are the last copies of the letters with the top count.

## Questions that lead there

1. Show `question`. What does the first round delete, and what is left?
2. How would you find the answer by following the rules exactly? Show `rounds`, then step through it.
3. How many rounds are there when the string is 500,000 copies of one letter?
4. Look only at the letter `a`. Which round takes the first `a`? Which takes the second? Do the other letters change that?
5. So can you say which round deletes a letter without playing any round? Show `stamp`, then step through it.
6. Which number in the bottom row tells you the round that empties the string?
7. What must be true of a letter for it to still stand when that round starts?
8. What do you need to remember about each letter to test that? Show `keep`, then step through it.
9. In what order do the kept letters come out, and why is that right?

## Traps

- **Keeping the first copies.** Ask which copy a round takes first. Let them run `abba-order`: the first copies give "ab", but the answer is "ba".
- **Listing the letters from a to z.** The answer keeps the order of the string. Let them run `three-way-tie`, where the answer starts with "n".
- **Keeping every copy of a top letter.** Ask how many copies are left when the final round starts. Let them run `repeated-letter`, where only one "k" stands.
- **Keeping only one top letter.** Several letters can share the top count. Let them run `tie-two-letters`.

## Prerequisites

- Counting letters with an array of 26 slots.
- Reading a string by position.
