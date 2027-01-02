## Pattern

A single pass that keeps the best candidate so far.

## Key insight

Of any two even words, one rules out the other: the longer one, or the earlier one on a tie. So one kept word stands for everything read so far, and only a strictly longer even word takes its place.

## Questions that lead there

1. Show `question`. Which of these words could be the answer at all?
2. Two words share the greatest even length. Which one do you return?
3. How would you check one word with no cleverness at all? Show `compare-all`, then step through it.
4. Look at the rows for the second and third words. What work was done twice?
5. You have read two even words of different lengths. Can the shorter one ever be the answer?
6. And if they have the same length, can the later one?
7. So how many words do you need to remember as you read?
8. When does a new word take the kept word's place? Show `keep-one`, then step through it.
9. What do you return if nothing was ever kept?

## Traps

- **Replacing on a tie.** With `>=`, the last of the tied words wins. Ask: "Which of the two came first?" Let them run `tie-first-wins`.
- **Taking the longest word first, then checking that it is even.** An odd word hides the even one behind it. Let them run `long-odd-ignored`.
- **Returning an empty string when nothing qualifies.** The task asks for two zeros, as text. Let them run `no-even-words`.
- **Counting empty pieces as words.** Splitting on every single space leaves empty pieces, and their length, 0, is even. In the version that compares each word with all the others, such a piece can be returned. Let them run `only-space`.

## Prerequisites

- Splitting a text into words, and a loop over a list.
- Telling an even number from an odd one with the remainder after dividing by 2.
