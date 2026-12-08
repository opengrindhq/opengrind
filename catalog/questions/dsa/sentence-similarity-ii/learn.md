## Pattern

Pairs that link things into groups, and a question about whether two items end up in the same group.

## Key insight

Similarity that carries through chains means belonging to the same group. Once the pairs are joined into groups, the question is just whether two words share a group.

## Questions that lead there

1. If a is like b and b is like c, must a be like c? Does the statement say so?
2. Which words can you reach from one word by following pairs?
3. Once two words are joined, do you need to look at the pairs again to answer a question about them?
4. Does the order of the words in the two sentences matter? What does that do to your check?
5. How would you find the group of a word quickly, when there are many pairs?

## Traps

- **Following pairs one step only.** Ask: "If a is like b and b is like c, what about a and c?" Let them run `chain-of-two-pairs`.
- **Ignoring position.** Ask whether the words must line up. Let them run `swapped-order`.
- **Case.** Ask whether the word Tea and the word tea count as the same word. Let them run `case-matters`.

## Prerequisites

- Lookup tables from words to values.
- Following links from one item to another, one step at a time.
