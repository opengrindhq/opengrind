## Pattern

Count different results by fixing the two ends, then asking what can sit between them. There are only 26 end letters to try.

## Key insight

For one end letter, its first and last copy leave the most room. Every middle that works with any two copies lies between those two. So one read there settles that end letter, and each different letter found gives one palindrome.

## Questions that lead there

1. Show `question`. Which palindromes can you pick from this word? Can the middle letter be the same as the ends?
2. How would you find them all with no cleverness? Show `every-triple`, then step through it.
3. After which step is the grid complete? What do the later steps add?
4. How many triples does a word of 100,000 letters have?
5. What two choices fix a three-letter palindrome? So how many can there be at all?
6. Take a as the end letter. The word has three a's. Which two should be the ends? Show `widest`, one stage at a time.
7. Can two copies further in ever allow a middle that the first and last copy don't?
8. So what must you know about each letter before you start? Show `first-to-last`, then step through it.
9. A letter comes twice between the two ends. How many palindromes does it give?
10. When does a letter give no palindrome at all? Find both cases in the picture.

## Traps

- **Counting positions, not letters.** Ask: "How many different palindromes are there in aaaa?" Let them run `four-letter`.
- **Leaving out the end letter as a middle.** Ask whether the middle may match the ends. Let them run `triple-letter`.
- **Reading past the last copy.** Ask where the middle must sit, compared with the last copy of the end letter. Let them run `ends-after-gap`.

## Prerequisites

- Reading a string by position.
- Noting the first and last place each value appears, in one pass.
- A set, which keeps one copy of each value.
