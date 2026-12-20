## Pattern

Compare two collections by how many of each item they hold, not by where each item sits.

## Key insight

The order of the letters doesn't matter, only how many of each letter a word uses. Sorting removes the order, and a count for each letter records exactly the how-many. With one count per letter, raised by the first word and lowered by the second, the words match when every count ends at zero.

## Questions that lead there

1. Show `question`. Listen and silent look different. What do they share?
2. If you shuffled the letters of one word, what would change and what would stay the same?
3. What could you do to both words so that two anagrams come out as the same string?
4. Show `sorted`, then step through it. Why does sorting keep the answer the same, and what does a position where the copies differ tell you?
5. What does sorting cost, and what does it work out that the question never asks for?
6. What do you really need to know about each letter? How many letters can there be?
7. Show `tally`, then step through it. Why does s add one and t take one away? What does a count of zero say about that letter?
8. Why does the tally need no separate check that the lengths are equal?
9. Could you just compare which letters each word uses? Show `letter-set`, then step through it. What did the sets forget?
10. Show `tally-counts`, then step through it on the same words. Which counts end away from zero, and what does each one say?

## Traps

- **Comparing only which letters appear.** Ask whether two words that use the same letters must use each one equally often. Let them run `same-letters-diff-counts`.
- **Missing the last letter.** Ask which letters the loop over the first word visits, and whether the last one is counted. Skipping it leaves that letter's count one below zero, so every pair of anagrams comes out false. Let them run `last-letter-matters`.
- **Checking only some counts.** Ask what a letter that appears only in the first word leaves behind, and whether the final check looks at it. Let them run `missing-one`.

## Prerequisites

- Strings, and reading them letter by letter.
- A list used as a count for each letter, found from the letter's place in the alphabet.
- Sorting the letters of a string.
