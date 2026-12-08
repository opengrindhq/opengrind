## Pattern

Store the words in a prefix tree, with a count at each node, and read the answers along each word's path.

## Key insight

Every prefix of a word is one node in a shared tree, and a node's count is how many words pass through it. So a word's answer is the sum of the counts along its path, and every shared prefix is counted once, in one place.

## Questions that lead there

1. How many prefixes are there in total, and how many would a full scan of the list touch?
2. If two words share their first three letters, how many times should the first three letters be stored?
3. What does a node count, and how do you update it when a word arrives?
4. Once the counts are in place, how do you get one word's answer from its path?
5. If a word appears twice, does each copy add to the counts? Why?
6. Could you find each word's answer without storing the shared prefixes separately?

## Traps

- **Counting distinct words.** Ask: "If the same word is in the list twice, how many entries does its prefix have?" Let them run `twins-trap`.
- **Missing earlier words.** Ask: "Could a word that comes earlier in the list share this prefix?" Let them run `earlier-words-trap`.

## Prerequisites

- Dictionaries or arrays of child links, one per letter.
- Counting along a path from the root.
