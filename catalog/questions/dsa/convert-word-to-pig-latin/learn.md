## Pattern

One scan to find a boundary, then build the answer from the pieces on each side of it.

## Key insight

The letters that move finish together and in the same order. So they can move as one piece, and the position of the first vowel says how long that piece is.

## Questions that lead there

1. Show `question`. Which characters move, which are new, and which never move?
2. What must we find before we touch any letter? Show `set-aside`, then step through it.
3. How would you follow the rule with no cleverness at all? Show `one-by-one`, then step through it.
4. Each move shifts one letter. How many letters did it write again?
5. Look at the blue letters at the end. Are they together? Did their order change?
6. So what is the one number we need before moving anything? Show `scan`, then step through it.
7. What is that number when the first letter is a vowel? Work it out for `Eat`, the third example.
8. And what is it when there is no vowel at all? Show `no-vowel`, then step through it.
9. What would happen to a word that starts with a capital vowel, if we compared only with small ones? Show `missed-capital`.

## Traps

- **Missing a capital vowel.** Ask what the word "Apple" should give. Let them run `upper-vowel-trap`.
- **Lowercasing the word itself.** The test needs a small letter, but the answer needs the original. Let them run `capital-cluster`.
- **Moving the punctuation too.** Ask what the first character of "(Hello)" is. Let them run `bracketed-hello`.
- **Expecting a vowel to turn up.** Ask where the scan stops on "rhythm". Let them run `no-vowel-word`.
- **Counting y as a vowel.** Ask them to read the rule again. Let them run `y-is-consonant`.

## Prerequisites

- Reading a string one character at a time.
- Taking part of a string and joining strings.
