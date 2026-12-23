## Pattern

Put every suffix into one trie, then count its nodes. Each distinct text is stored once.

## Key insight

Every substring is the beginning of some suffix. Equal texts follow the same path from the root, so a substring is new exactly when its last letter needs a new node.

## Questions that lead there

1. Show `question`. How many substrings are there if you count every start and end? Which of them are the same text?
2. How would you count each text once, with no cleverness? Show `collect`, then step through it.
3. Look at the first row of cells. To add `aaba` after `aab`, how many letters were copied? How many of them were new?
4. So for one start, how could you move from one substring to the next for the price of one letter?
5. Two suffixes begin with the same letters. How could you store both so that the shared part is there once?
6. Show `trie` and step through the first suffix. What does the path from the root to a node spell?
7. Step into suffix 1. It reads `a`, and the node is already there. What does that tell you about this text?
8. Then it reads `b` and there is no branch. What does one new node mean?
9. The walk ends with 8 nodes below the root. What does the root itself spell, and what is the answer?

## Traps

- **Counting every place.** Ask how many different substrings two equal letters give. Let them run `repeat-pair`.
- **Comparing only neighbouring suffixes.** Ask which earlier suffix begins with ab in abab, and whether it is the one just before. Let them run `abab-trap`.
- **Not going back to the root for each suffix.** Ask what text a path spells if the second suffix carries on from the first one's last node. Let them run `example-4`.
- **Forgetting the empty substring.** Ask for the answer for a single letter. Let them run `single-letter`.

## Prerequisites

- Strings and positions in them.
- A set, and why it keeps equal items once.
- A tree of maps, where each node leads to its children by letter.
