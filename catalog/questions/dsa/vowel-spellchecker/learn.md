## Pattern

Hash map lookup on a normalized key: rewrite each word so that words that should match become the same text.

## Key insight

Two words fit a rule exactly when they become the same text once the difference is removed. Lower case removes the case, and a star for each vowel removes the choice of vowel. So one lookup replaces a pass over the list.

## Questions that lead there

1. Show `question`. Why does `HAT` get `Hat`, and not `hot` or `hat`?
2. How would you answer one query by following the rules word for word? Show `scan`, then step through it.
3. Which query cost the most comparisons, and how many is that for 5,000 words and 5,000 queries?
4. Take the any-case rule. What could you do to `Hat` and `HAT` so that a plain equality check says they match?
5. What more would you do so that `hot` and `hut` become the same text too?
6. If each word is stored under that text, what do you do when a second word has the same text? Show `build`, then step through it.
7. Which rule needs no new text, only a way to ask whether the query is in the list?
8. Show `answer`, then step through it. In which order do the lookups go, and when do they stop?
9. Every word that fits with case ignored also fits the vowel rule. So why not ask the vowel table first? Show `wrong-order` and find the step that goes wrong.

## Traps

- **Asking the vowel table before the any-case table.** An earlier word may fit only by its vowels. Let them run `case-before-vowel`.
- **Letting a later word replace an earlier one.** Ask which word a table should keep when a key comes up twice. Let them run `first-of-two-cases`.
- **Skipping the check for the same text.** The any-case table may hold an earlier spelling. Let them run `exact-beats-capital`.
- **Turning vowels into stars before lowering the case.** A capital vowel is then missed. Let them run `example-3`.
- **Deleting vowels instead of replacing them.** Words of different lengths then get the same key. Let them run `vowel-swaps`.
- **Treating y as a vowel.** Let them run `hot-hat-kite`.

## Prerequisites

- Hash maps and hash sets: storing under a key, and checking whether a key is there.
- Building a new string from an old one, letter by letter.
