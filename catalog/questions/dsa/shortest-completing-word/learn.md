## Pattern

Frequency counting: count what is needed once, count what each candidate has, and compare the two. One pass keeps the shortest candidate that has enough.

## Key insight

Which copy of a letter a word uses doesn't matter, only how many copies it has. So a word completes the plate exactly when none of its counts is below the plate's. The plate is counted once and serves every word.

## Questions that lead there

1. Show `question`. Which characters of the plate matter, and which can you skip?
2. Check the first word by hand. It has an s and an o, so why does it not complete the plate?
3. So what must you know about each letter of the plate? Does its place on the plate matter?
4. Show `tally`, then step through it. What do the capital S and the small s have in common? How often do you need to do this for a thousand words?
5. Now count one word's letters too. What do you compare, and what makes the word fail?
6. Do extra letters in the word do any harm?
7. What do you have to remember as you go through the words?
8. Say you already have a four-letter word that works. What can you say about a six-letter word before counting it? And about another four-letter word?
9. Show `compare`, then step through it. Why are two of the words never counted?
10. Would it be enough to ask whether each letter appears in the word? Show `only-appears`, then step through it. What did the check forget, and why was the right answer turned away?
11. How many different letters can there be? What does that mean for the space you need?

## Traps

- **Checking only that a letter appears.** Ask: "The plate has two m's. How many does the word need?" Let them run `repeated-letter-trap`.
- **Taking the last of the tied words.** Ask: "Two words complete the plate and are equally short. Which one do you return?" Let them run `tie-first-wins`.
- **Forgetting that capitals count.** Without lower case, a capital on the plate is skipped like a digit. Ask: "What does your code do with a capital A?" Let them run `example-2`.

## Prerequisites

- Strings, read one character at a time.
- A list of 26 numbers, or a dictionary, used as a count for each letter.
