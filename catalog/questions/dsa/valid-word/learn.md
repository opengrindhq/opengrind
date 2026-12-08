## Pattern

Read a string once and keep a few flags about what you have seen, then decide at the end.

## Key insight

Each rule is about which kinds of characters appear. A digit, a letter that is a vowel, and a letter that is not a vowel are three different kinds. Two flags and one walk cover all the rules together.

## Questions that lead there

1. Which rules can you check from one character alone? Which need the whole word?
2. Is a digit a consonant? What does the rule say a consonant is?
3. Are the vowels only the lower-case letters?
4. Which single character can make the whole word invalid straight away?
5. What do you need to remember about the letters you have passed?

## Traps

- **Digits as consonants.** Ask whether a digit is a letter, and what a consonant is. Let them run `digit-trap`.
- **Lower-case vowels only.** Ask whether the rule says the vowels count in one case only. Let them run `upper-vowel-trap`.
- **Forgetting the length.** A word of two characters can have a vowel and a consonant and still be invalid. Let them run `too-short`.

## Prerequisites

- Looping over a string one character at a time.
- Boolean flags and early return.
- Character ranges, such as `a` to `z`.
