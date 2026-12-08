## Pattern

Count distinct items by building one structure that stores each item once, then count what it adds.

## Key insight

Every distinct substring starts somewhere, so it is a prefix of some suffix. If every suffix goes into one prefix tree, then a substring is new exactly when reading it creates a node. Repeats walk down existing nodes and add nothing.

## Questions that lead there

1. How many substrings does a string of length n have if you count each start and end position?
2. Which of those are the same text? Find two of them in the string aba.
3. Take all the suffixes and insert them one at a time into a tree of characters. What does a repeated prefix do?
4. So what does one new node mean?
5. What do you need to add to get the empty substring too?

## Traps

- **Counting every position.** Ask how many different substrings a pair of equal letters gives. Let them run `repeat-pair`.
- **Only comparing neighbours.** Ask what the shared prefix of two suffixes is when they are not next to each other in the original order, such as ab and abab. Let them run `abab-trap`.
- **Forgetting the empty one.** Ask what the answer is for a single letter. Let them run `single-letter`.

## Prerequisites

- Strings and indexing by position.
- Prefix trees, or any way to store strings in a set and check membership.
