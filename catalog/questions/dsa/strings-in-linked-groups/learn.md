## Pattern

Union-find where items are linked by a small change. Give each item a few keys, so that two linked items always share one, and join items that share a key.

## Key insight

Two words are one move apart exactly when they share a key: a word's own letter set, or that set with one letter dropped. A swap is one letter dropped and another added, so both words drop to the same set. So no two words ever need to be compared.

## Questions that lead there

1. Show `question`. xy and zq share no letter. Why are they in the same group?
2. How can you tell from two letter sets that one move is enough?
3. How would you find the groups with no cleverness at all? Show `every-pair`, then step through it.
4. What does each arrow in it mean, and which word stands for a group?
5. How many pairs is that for 20,000 words? How many of those tests find nothing?
6. Suppose each word waits in a box for its letters. Which boxes can another word look in to find an add or a remove?
7. Does that find every link? Show `smaller-only`, then step through it. Which box did both words look in?
8. What should each word leave behind, so that ab and ac meet? Show `boxes`, then step through it.
9. Stop where ab is placed. Which two words does it meet, and what does that do to their groups?
10. How do you store these groups in code? Show `join`, then step through it. Ask why the root moves, and not the word.
11. Can two words share a box and still be more than one move apart?
12. How many boxes does one word use at most?

## Traps

- **Linking only adds and removes.** Ask what ab and ac have in common once each drops a letter. Let them run `swap-only`.
- **Leaving out the word's own set as a key.** Then a word never meets the same word plus one letter. Let them run `growing-chain`.
- **Skipping the empty set.** Two one-letter words share no other key. Let them run `example-3`.
- **Building keys from the text, not the letters.** With its a dropped, dcab reads dcb, not bcd. Let them run `example-4`.
- **Moving the word and not its root.** When ab meets a second group, the first one is left behind. Let them run `example-4`.
- **Linking any two words that differ by two letters.** Two added letters are two moves. Let them run `size-gap`.
- **Counting different letter sets, not words.** Every copy counts towards the size of its group. Let them run `all-same-word`.

## Prerequisites

- Hash maps.
- Groups kept with parents and roots.
- Storing a set of letters as the bits of a number.
