## Pattern

Recursion on a trie: choose every word's first letter, split the words into groups, and solve each group the same way. Remember each group's answer (memoization).

## Key insight

A first letter decides which words can still share. Words under different nodes never meet again, so each group is a smaller copy of the question, and the costs just add up.

## Questions that lead there

1. Show `question`. Which nodes do two words share as written, and why no more?
2. Would one fixed order for every word do, such as alphabetical? Show `letters-in-order`, then step through it.
3. Where did the two b's of `bab` go, and which word needed them?
4. Look at the root only. What does choosing a first letter for each word decide?
5. Show `first-letters` with `bab` starting with a. Can `bb` and `b` share a node now?
6. Show the second choice. What question is left under node b?
7. How do you count the nodes for one choice of first letters?
8. Can you tell from the top which choice is best? What do you do if you can't?
9. Show `every-pick`, then step through it. Which boxes ask a question already answered?
10. What would you store, and under what key, so that `ab` with `b` and `b` with `ba` find the same answer?

## Traps

- **Sorting every word.** Ask which word needed the letters at the back. Let them run `sorting-trap`.
- **Following the letter that most words hold.** Ask what the other letter would save further down. Let them run `example-4`.
- **Not counting a node with nothing left under it.** Ask how many nodes three different one-letter words need. Let them run `three-singles`.
- **Removing every copy of the chosen letter.** Ask how many letters one node holds. Let them run `three-copies`.
- **Leaving out the root.** Ask what the trie holds before any word goes in. Let them run `single-letter`.

## Prerequisites

- What a trie is, and when two words share a node.
- Recursion, and what ends it.
- Memoization: keeping a function's answers by its arguments.
