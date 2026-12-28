## Pattern

Read every word from both ends at once, and store the words in a trie whose steps are pairs of letters.

## Key insight

One step takes a front letter and the matching back letter. An earlier word is both the start and the end of a later one exactly when its steps are the later word's first steps. So one walk down a trie meets every earlier word that counts.

## Questions that lead there

1. Show `question`. Which other pairs in this list count, and why does "a" not count for "abab"?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 words?
4. The start check reads from the front, and the end check from the back. Could one pass do both?
5. Show `both-ends` up to the words as steps. What does one box hold?
6. Go on to the first and second steps. Why is "a" out after one step, and why is "ab" in after two?
7. Many words begin with the same steps. How could they share them? Show `walk`, and step through the first two words.
8. What does the number on a node tell a later word that walks past it?
9. Step through the rest. Why does the walk go on after the two letters pass each other?
10. How many steps does the whole list take, in terms of its letters?

## Traps

- **Checking only the start.** Ask: Does the word a end the word ab? Let them run `prefix-not-suffix`.
- **Adding only at the first stop.** Ask how many earlier words the last word meets on its walk. Let them run `growing-run`.
- **Marking a stop with yes or no.** Ask what happens when the same word comes three times. Let them run `three-equal`.
- **Stopping at the middle.** Ask whether an earlier word can be longer than half of the later one. Let them run `mixed-lengths`.
- **Counting a word with itself.** Ask when a word's own stop should go into the trie. Let them run `single-word`.
- **A 32-bit total.** Ask how many pairs 100,000 equal words make. Let them run `large-all-same`.

## Prerequisites

- Maps looked up by a key made of two letters.
- Following a path down a tree one step at a time.
