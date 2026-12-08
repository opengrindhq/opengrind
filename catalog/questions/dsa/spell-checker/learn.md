## Pattern

Prefix search over a set of words. The answer depends on how far the query keeps matching, letter by letter.

## Key insight

Every word that shares the longest matching prefix passes through the same point as you walk the query. If you record at each point the words that pass through it, the answer is the list stored where the walk stops. The exact-match check is separate: a query that is a word returns nothing, even though it also matches itself.

## Questions that lead there

1. What should the answer be when the query's first letter matches no word at all?
2. Take the query one letter at a time. What does each leading part still match?
3. Where does the match stop? Which words are still in play at that point?
4. If you could note, at every point, the words that pass through it, could you answer without scanning again?
5. What should happen when the query is itself one of the words?

## Traps

- **Suggesting words that share only the first letter.** Ask how far each suggestion really matches the query. Let them run `internel-typo`.
- **Suggesting words for a correct spelling.** Ask what the answer should be when nothing needs fixing. Let them run `exact-in-middle`.
- **Treating capital and small letters as the same.** Ask whether the statement says anything about case. Let them run `case-matters`.
- **Returning every word when nothing matches.** Ask what the empty case should give. Let them run `no-shared-start`.

## Prerequisites

- Strings and comparing them letter by letter.
- Hash maps or arrays of children.
