## Pattern

Sort each item into one group as you read it. One pass with a few counters answers the question.

## Key insight

Decide what kind of character you have before you count it. Spaces come first, then letters, and letters are lowered so that one short list of vowels covers both cases.

## Questions that lead there

1. For one character, how many groups could it belong to?
2. Does a capital A belong to a different group from a lowercase a? Should it?
3. Is every letter that is not a vowel a consonant? Check the statement for the letter y.
4. Once a character is in one group, does it need to be looked at again?

## Traps

- **Counting only lowercase vowels.** Ask what happens to a capital A. Let them run `mixed-case-vowels`.
- **Counting y as a vowel.** Ask which letters the statement lists. Let them run `only-y`.
- **Counting spaces as consonants.** Ask whether a space is a letter. Let them run `padded-spaces`.

## Prerequisites

- Looping over the characters of a string.
- Using if and else to sort items into groups.
