## Pattern

Store the words in a prefix tree read backwards, then walk back from each new letter.

## Key insight

A match must end at the newest letter, so reading the words backwards lets every query start in the same place. A walk stops as soon as no word continues, so it never goes past the longest word.

## Questions that lead there

1. Where in the stream must a match end?
2. How many of the newest letters could a match use?
3. If you checked every word on each query, how many checks would that be?
4. How would you store the words so that a walk from the newest letter finds them?
5. When can a walk stop early?
6. Does a word need to end where the tree ends, or only at a marked node?

## Traps

- **Keeping too few letters.** Ask: "How many letters does the longest word need, including the newest?" Let them run `whole-word-at-end`.
- **Stopping only at leaves.** Ask: "If the word b is also the start of ab, is b still a match?" Let them run `word-before-longer`.
- **Checking whether the stream contains a word, not whether it ends with one.** Ask whether the stream has to end with the word or only contain it. Let them run `prefix-not-suffix`.

## Prerequisites

- Tries, and how words share their first letters.
- Turning a problem about endings into one about beginnings by reversing the strings.
