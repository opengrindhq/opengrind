## Pattern

Sort things into bins by a label that equal items share. Words that are anagrams get the same label.

## Key insight

Anagrams use the same letters the same number of times. Any label that depends only on that, such as the letter counts, is the same for every anagram and different for every other word. So you can key each word once and collect the groups.

## Questions that lead there

1. How would you check whether two words are anagrams? What is that check costing you when there are many words?
2. What stays the same when the letters of a word are shuffled?
3. Could you give every word a label that its anagrams all share?
4. What should the label of a word with no anagrams look like? Does it still belong in the answer?
5. How do you collect all words with the same label?

## Traps

- **Matching on which letters appear.** Ask whether aab and ab are anagrams. Let them run `repeat-letters-trap`.
- **Dropping words that have no anagram.** Ask whether a lone word belongs in the answer. Let them run `singleton-trap`.
- **A count key with no separator.** Counts 11 and 0 run together look like 1 and 10. Let them run `count-key-collision`.
- **Forgetting the empty word.** Ask what label an empty word gets, and whether two empty words are a group. Check `empties-and-a-letter`.

## Prerequisites

- Maps from a key to a list of values.
- Counting letters in a string, and what makes two counts equal.
