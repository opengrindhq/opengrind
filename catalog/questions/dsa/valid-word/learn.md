## Pattern

Read a string once, remember a few true or false facts about it, and decide at the end.

## Key insight

Each character tells you everything it can the moment you read it. A symbol makes the word invalid at once. A vowel or a consonant sets its own flag to true, and nothing later can undo that. A digit changes nothing.

## Questions that lead there

1. Show `question`. Which rules can you check on one character, and which need the whole word?
2. You could read the word once for symbols, once for a vowel and once for a consonant. What gets repeated?
3. What do you need to remember about the characters already read? Show `walk`, then step through it.
4. After one vowel, does a second vowel change anything?
5. Which character can settle the answer on its own? Show `symbol`, then step through it.
6. Is a digit a consonant? What does the statement say a consonant is? Show `digit-mistake`, then step through it.
7. Is a capital E a vowel? Show `capital-mistake`, then step through it.
8. Which rule have we not checked by reading characters? Where should it go?

## Traps

- **Taking a digit for a consonant.** Ask: "Is a digit a letter?" Let them run `digit-trap`.
- **Missing capital vowels.** Ask: "Does the rule count vowels in one case only?" Let them run `upper-vowel-trap`.
- **Forgetting the length.** Ask: "Can a word have a vowel and a consonant and still be invalid?" Let them run `too-short`.
- **Letting a symbol through.** Ask: "What does your code do when it reads a symbol?" Let them run `hash-sign`.
- **Taking y for a vowel.** Ask: "Which letters does the statement list as vowels?" Let them run `rhythm`.

## Prerequisites

- Looping over the characters of a string.
- True or false values, and returning early from a function.
- Testing whether a character is a digit or a letter.
