## Pattern

Store the words in a trie with a count on every node, then add up the counts along each word's path.

## Key insight

Each prefix is one node, and a word passes through it exactly when it starts with that prefix. So the node's count is the prefix's score, and one walk along a word meets all its scores.

## Questions that lead there

1. Show `question`. What are the prefixes of `tea`, and which words start with `te`?
2. How would you find one word's answer with no cleverness at all? Show `scan`, then step through it.
3. Which scans gave a score you already had? How many checks is this for 1,000 words of 1,000 letters?
4. When one word is read, which scores does it raise? Show `tally`, then step through it.
5. Why must every word be in before you add up any answer?
6. The map keeps `t`, `te` and `tea` as three strings. What do they share?
7. Could you move from `te` to `tea` without building a new string? Show `build`, then step through it.
8. What does the count on a node tell you once every word is in?
9. Where on the tree are all the prefixes of `ten`? Show `read`, then step through it.
10. How many steps does the whole list take, in terms of its letters?

## Traps

- **Counting a repeated word once.** Ask: "The same word is in the list twice. How many entries start with its first letter?" Let them run `twins-trap`.
- **Missing earlier words.** Ask: "Can a word that comes earlier in the list raise this prefix's score?" Let them run `earlier-words-trap`.
- **Adding up while still inserting.** Ask what the first word's total misses if it is read before the second word goes in. Let them run `earlier-words-trap`.
- **Adding only the last count.** Ask what that one node stands for, and where the shorter prefixes are. Let them run `twins-trap`.

## Prerequisites

- Maps or arrays looked up by a letter.
- Following a path down a tree one step at a time.
