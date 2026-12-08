## Pattern

Walk a list of pieces and a string together, matching each piece where the last one ended.

## Key insight

The words must line up end to end from the start of the target. Each word has to match exactly where the previous one finished. A mismatch means no; a full match at any word means yes.

## Questions that lead there

1. Where must the first word match?
2. After it matches, where does the next word have to start?
3. When can you say yes early, without checking the remaining words?
4. Does a word that ends exactly at the end of the target still count?

## Traps

- **Only the first word.** Ask what the second word has to do. Let them run `first-word-only`.
- **Stopping in the middle of a word.** Ask whether the target may end partway through a word. Let them run `one-word-part`.
- **Using every word.** Ask whether the leftover words matter. Let them run `two-words-exact`.

## Prerequisites

- Strings and substring checks.
- Keeping a position while moving through a list.
