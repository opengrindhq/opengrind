## Pattern

Turn each item into a canonical key, then count the distinct keys. Two items with different text can still share a key.

## Key insight

The answer is the number of different codes, not the number of different words. A code is just the letters' codes joined together, so one code can come from several words. Storing each code in a set counts each one once.

## Questions that lead there

1. What is the answer for ["ee", "i"]? What does each word turn into?
2. Does the order of the letters change the code? Try ab and ba.
3. Which kind of collection holds each value only once, no matter how often you add it?
4. Why do you need the codes to compare, instead of the words?
5. How much work does each word cost, as a function of its length?

## Traps

- **Counting words.** Ask: "Can two different words give the same code?" Let them run `same-code-trap`.
- **Grouping by letters.** Ask whether two words with the same letters in a different order should count as one code. Let them run `anagram-trap`.
- **Repeated words.** Ask what a repeated word should add to the count. Let them run `repeated-word`.
- **Two words, one code.** Ask what the code of a pair of letters looks like. Let them run `same-code-pair`.

## Prerequisites

- Strings, and joining strings together.
- Sets, and how a set keeps each value once.
