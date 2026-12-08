## Pattern

Group items by a derived key once, then answer each query from the group it falls in.

## Key insight

A call can only clash with words that share its abbreviation. Keeping distinct words per abbreviation turns each call into one lookup and one small comparison.

## Questions that lead there

1. Which words could possibly make a call false?
2. Does a word clash with itself? What about a repeated copy of it?
3. How often is the abbreviation computed, and could you compute it once?
4. What do you need to store for each abbreviation to answer a call?
5. For a call, which group do you check, and what makes the answer true?

## Traps

- **Abbreviation exists, so false.** Ask: "If the only match is the word itself, is there a clash?" Let them run `exact-match-only`.
- **Any word with that abbreviation.** Ask: "The group holds dig. Does that matter for dog?" Let them run `shared-abbr`.
- **Repeated dictionary words.** Ask: "If the dictionary lists a word twice, how many different words is that?" Let them run `repeated-plus-other`.

## Prerequisites

- Hash maps and sets.
- Writing a small function that turns a string into a key.
