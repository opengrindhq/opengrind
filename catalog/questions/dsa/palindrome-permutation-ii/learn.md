## Pattern

Backtracking over the left half only: build each different left side, then mirror it around the middle letter.

## Key insight

The left side of a palindrome decides the right side, and a letter without a partner can only stand in the middle. So each different left side gives exactly one palindrome.

## Questions that lead there

1. Show `question`. What makes a word a palindrome?
2. How would you find them all with no cleverness? Show `every-ordering`, then step through it.
3. How many of those orderings were useful? How many are there for 16 letters?
4. Show `left-decides`, one part at a time. Once the left side is chosen, what is still free to choose?
5. If a letter appears four times, how many copies can the left side use? What if it appears once? Show `share-out`, then step through it.
6. What if two different letters each have a spare copy? Show `two-spares`.
7. Now build every left side. Which letters can go in the next place? Show `build-left`, then step through it.
8. At the first place there are two copies of b. Why does b get only one line? Show `each-copy`, then step through it.
9. What does the time depend on: the number of orderings, or the number of palindromes?

## Traps

- **Forgetting the middle letter.** Ask: "Where does the letter with no partner go?" Let them run `odd-length-pair`.
- **Trying each copy as its own choice.** Ask: "Does it matter which of two equal letters goes first?" Let them run `repeated-half`.
- **Returning nothing whenever a letter has a spare.** Ask: "How many spare letters can a palindrome hold?" Let them run `odd-length-pair`.
- **Never putting a letter back.** Ask: "After one left side is finished, which copies are free again?" Let them run `pair-of-pairs`.

## Prerequisites

- Counting letters in a string.
- Recursion that makes a choice, goes on, then takes the choice back.
