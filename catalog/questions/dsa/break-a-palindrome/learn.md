## Pattern

Greedy: scan from the left and take the first change that makes the word smaller.

## Key insight

The first difference decides which word is smaller, so the earliest letter that can go down to a wins. Letters come in equal pairs, so that letter is always in the left half. If the left half is all a, the word has to grow, and raising the last letter to b hurts least.

## Questions that lead there

1. Show `question`. If you change one letter, which other letter does it stop matching?
2. How would you find the best word with no cleverness at all? Show `every-change`, then step through it.
3. Two rows turn a letter into a. Why does the earlier one win?
4. Which position gave no word at all, and why?
5. Say a letter on the right can go down to a. What about its partner on the left, and which of the two would you change? Show `partners`.
6. So which letters are worth looking at, and what do you do at the first one above a? Show `scan`, then step through it.
7. What if every letter in the left half is already a? Is there still a change that works?
8. The word must grow now. Which place hurts least, and which letter? Show `all-smallest`, then step through it.
9. What happens to a word of one letter?

## Traps

- **Scanning the whole word.** Ask: "Your scan stopped on the middle letter. Which letter does it stop matching?" Let them run `deep-middle`.
- **Setting the last letter to a.** Ask: "Is the word any different after your change?" Let them run `two-as`.
- **Raising the first letter when all are a.** Ask: "The word has to grow. Is it better to grow early or late?" Let them run `all-as`.
- **Forgetting the one-letter word.** Ask: "Which letter is its partner?" Let them run `single-letter`.

## Prerequisites

- Strings as sequences of letters, and comparing them in alphabetical order.
- Palindromes, and how to find a letter's mirrored position.
