## Pattern

Store a collection up front, then answer many queries by comparing each query with the stored items, stopping early when a bound is passed.

## Key insight

A match means exactly one differing position between two words of the same length. An exact match has zero differences, so it does not count. Counting differences and stopping at two keeps each comparison cheap.

## Questions that lead there

1. Which stored words could match a search word at all? What must they have in common with it?
2. Two words of the same length: how do you tell that exactly one letter changed?
3. Does a stored word match itself? Why not?
4. When can you stop comparing a pair of words early?
5. Is there a faster way than comparing every stored word? When would building one be worth it?

## Traps

- **Accepting an exact match.** Ask: "Does searching for a stored word need a change?" Let them run `exact-match-trap`.
- **Ignoring the length.** Ask: "Can changing one letter add a letter?" Let them run `length-trap`.
- **Changing a letter to itself.** Let them run `all-same-letters`, where the same letter gives no change.
- **Not reading the last letter.** An off-by-one in the loop misses a change there. Let them run `change-at-the-end`.

## Prerequisites

- Strings and indexing by position.
- Storing a collection and looping over it.
- Writing a small class with methods that share state.
