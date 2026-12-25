## Pattern

Prefix check: compare the front of each string with a shorter string, and count the matches.

## Key insight

If the prefix has `m` letters, only the first `m` letters of a word decide whether it counts. Letters after those can't change the answer, and a word with fewer than `m` letters can never match.

## Questions that lead there

1. Show `question`. Which of these words would you count, and what did you look at to decide?
2. One word has the prefix inside it, but not at the front. Does it count?
3. How many letters of a word do you need to look at? Can any letter after those change the answer?
4. So what do you do with each word? Show `front`, then step through it.
5. Before the last step, ask: the last word has only two letters. What do you get when you take its first three, and does it count?
6. One word equals the prefix exactly. Why does the same check count it, with no extra rule?
7. What if we just asked whether the word contains the prefix? Show `anywhere`, then step through it.
8. How much work is this for `n` words and a prefix of `m` letters?

## Traps

- **Searching the whole word.** Ask: "At which position does the prefix have to be found?" Show the picture of the wrong turn, then let them run `inside-trap`.
- **Matching only the first letter.** Ask how many letters the prefix has, and how many the check looks at. Let them run `first-letter-trap`.
- **Comparing the whole word with the prefix.** This counts only exact copies. Ask what happens to a word that goes on after the prefix. Let them run `mixed-typical`.
- **Stopping when the shorter string runs out.** Two agreeing letters are not enough for a prefix of three. Let them run `shorter-than-prefix`. A loop over the prefix's positions with no length check reads past the end of the word on the same test.

## Prerequisites

- Taking the first few letters of a string, or reading a letter by its position.
- Counting matches while looping over a list.
