## Pattern

Build up from short words. Each word depends on the word one letter shorter, so check the words in an order where the shorter ones are decided first.

## Key insight

A word is buildable when every shorter prefix of it is in the list. Sorting puts those prefixes first, so one pass with a set answers each check.

## Questions that lead there

1. Which words can you build with no help from other words?
2. For a longer word, which shorter word has to be there first?
3. Is it enough to see that the shorter word is in the list, or must it be buildable too?
4. In what order should the words be checked so the shorter ones are always decided first?
5. Once a word is known to be buildable, what does that tell you about the words that grow from it?
6. If two buildable words have the same length, how do you pick one?

## Traps

- **Checking only the word one letter shorter.** Ask: "Does the shorter word need anything else in the list?" Let them run `parent-only-trap`.
- **Keeping the first longest word in the input.** Ask which word should win a tie. Let them run `tie-input-order-trap`.
- **Forgetting the one-letter words.** Ask what a single letter needs before it counts. Let them run `single-letter`.

## Prerequisites

- Strings, and the idea of a prefix.
- Sets, and checking membership quickly.
- Sorting strings in alphabetical order.
