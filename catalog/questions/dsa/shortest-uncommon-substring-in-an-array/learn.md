## Pattern

Count each substring once per string in a hash map, then read each string's substrings in the order the answer wants.

## Key insight

A substring of a string is uncommon exactly when only one string in the list contains it. One count for each substring settles the question for every string at once.

## Questions that lead there

1. Show `question`. The first string has three letters. Which of them does no other string contain?
2. In the second string every letter is shared. What do you try next?
3. How would you find the answers with no cleverness at all? Show `check-pieces`, then step through it.
4. We found that c is uncommon. Why didn't we stop there?
5. Look along the lower row. How many times did we search for the letter a?
6. What one number about a piece would tell every string whether it is uncommon?
7. How do you work out that number in one trip through the strings? Show `count-strings`, then step through it.
8. The second string has the letter a twice. How much should it add to the count?
9. The counts are ready. In what order should a string read its pieces, so that it can stop at the first count of one? Show `first-alone`, then step through it.
10. What do you return when every count in a row is above one?

## Traps

- **Taking the leftmost uncommon substring.** Ask: "Two letters are both uncommon. Which one does the question want?" Let them run `trap-leftmost`.
- **Counting every appearance.** Adding one each time a substring appears makes a repeated letter look shared. Let them run `repeat-inside-one-string`.
- **Sorting by the alphabet alone.** A longer substring can then come before a shorter one. Let them run `example-4` and compare the first answer.
- **Skipping equal strings.** Leaving out every string equal to this one, not only this one, makes twins look uncommon. Let them run `identical-pair`.

## Prerequisites

- Listing every substring of a string with a start and an end.
- Hash maps for counting, and sets for keeping one copy of each item.
- Sorting by two things: length first, then the alphabet.
