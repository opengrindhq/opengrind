## Pattern

Filtering a list of items by a rule about every part of each item. Here each item is a word and each part is a letter.

## Key insight

Turn each word into the set of letters it uses. A word is good when that set sits inside the allowed set. Store each set as a bit pattern, so the test becomes a single operation.

## Questions that lead there

- Which letters decide whether a word counts?
- If you check only one letter of a word, what can you still miss?
- Can two sets be compared in one step?

## Traps

- Checking only the first letter of a word is quick but wrong. It fails on `first-letter-trap`.
- Counting a word when any one letter is allowed is too generous. It fails on `any-not-all`.

## Prerequisites

- Sets and subsets.
- Bit operations on integers.
