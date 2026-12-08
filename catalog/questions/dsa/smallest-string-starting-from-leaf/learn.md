## Pattern

Walk the tree once, keep the path you are on, and reduce each leaf to a word you can compare.

## Key insight

A word starts at the leaf and ends at the root, but a walk down the tree meets the root first. So the letters must be read backwards at each leaf. Keeping only the current path, and one best word, is enough.

## Questions that lead there

1. How many words does a tree with many leaves give? Must you hold all of them to find the smallest?
2. On the way down, which letter do you meet first? Which letter must the word start with?
3. If you keep the letters by depth, what happens to the entries when you move to another branch?
4. When two words are compared, which one wins if one is a prefix of the other?
5. A deep chain can be too deep for recursion. How could you walk the tree without it?

## Traps

- **Reading each word from the root.** Ask which letter the word starts with. Let them run `two-nodes`.
- **Shortest word first.** Ask whether a shorter word is always smaller. Let them run `shorter-trap`.
- **Equal letters everywhere.** Ask which leaf wins when every letter is the same, and one word is a prefix of the other. Let them run `equal-prefix`.

## Prerequisites

- Tree traversal, with a stack or recursion.
- Comparing strings in dictionary order.
