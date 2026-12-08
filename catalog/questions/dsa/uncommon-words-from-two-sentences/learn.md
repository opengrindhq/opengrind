## Pattern

Tally items across everything you were given, then keep the ones with a tally of exactly one.

## Key insight

A word is uncommon when its total count over both sentences is one. That single total handles words shared by both sentences and words repeated inside one sentence.

## Questions that lead there

1. Which words in s1 could possibly be uncommon?
2. If a word is in both sentences, can it be uncommon?
3. If a word appears twice in s1, can it be uncommon?
4. What single number about each word decides the answer?
5. How would you get that number for every word in both sentences at once?

## Traps

- **Only one sentence.** Ask: "A word that appears only in s2. Is it uncommon?" Let them run `only-first-trap`.
- **Shared words.** Ask: "A word that appears once in each sentence. Is it uncommon?" Let them run `one-sided-trap`.
- **Repeats.** Ask: "A word that appears twice in s1 and not at all in s2. Should it be in the answer?" Let them run `repeated-in-one`.

## Prerequisites

- Splitting a string into words.
- Counting items with a dictionary or map.
