## Pattern

Scan a list of words in order, and stop at the first one that passes a simple test on its start.

## Key insight

The answer is the first word whose opening letters match the search word. The words are already in order, so the first hit is the answer, and nothing after it needs a look.

## Questions that lead there

1. Work the example `bake the cake` with `ca` by hand. Which word is the answer, and why not the others?
2. Does the search word have to match the whole word, or only its beginning?
3. If two words match, which one does the question want?
4. What happens when the search word is longer than a word in the sentence?
5. How would you find the start of each word in the sentence?

## Traps

- **Looking inside the word.** Ask: "Does the search word have to begin the word?" Let them run `substring-trap`.
- **Taking the last match.** Ask: "The question asks for the first match. What should happen to later matches?" Let them run `last-match-trap`.
- **Short words.** Ask what happens when a word is shorter than the search word. Let them run `search-longer-than-words`.

## Prerequisites

- Strings as sequences of characters, and splitting text into words.
- Checking whether one string starts with another.
