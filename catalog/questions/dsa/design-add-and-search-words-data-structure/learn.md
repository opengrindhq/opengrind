## Pattern

A tree of letters, one branch per letter, with a mark where words end. A dot in a query means every branch is tried.

## Key insight

Words that begin the same way share their first nodes, so the structure holds each prefix once. A search follows the query one letter at a time. A dot is the one place where the search has to try more than one branch.

## Questions that lead there

1. Take the two words cat and cart. Which letters could be shared by both, and where should they split?
2. If a search only walks the letters, how does it tell cat apart from ca?
3. What should the search do when it reaches a dot instead of a letter?
4. Where does a word end in the structure, and how is that recorded?
5. With at most two dots in a query, how much work can a single search do?

## Traps

- **Treating a dot as a plain character.** Ask: "What should a dot in the query match?" Let them run `dot-query-trap`.
- **Matching a prefix.** Ask: "Is zeb a word you added, or only the start of one?" Let them run `prefix-only`.
- **Repeated words.** Ask what happens when the same word is added twice. Let them run `repeat-add`.

## Prerequisites

- Dictionaries or maps keyed by letters.
- Recursion over a tree: visiting a node's children and combining their answers.
