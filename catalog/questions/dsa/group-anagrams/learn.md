## Pattern

Group items with a hash map, using a key that is the same for every item that belongs together.

## Key insight

Shuffling a word changes the order of its letters, never which letters it has or how many of each. So a key made only from those, such as the sorted letters or the letter counts, is shared by all its anagrams and by no other word. One lookup then finds the group.

## Questions that lead there

1. Show `question`. How can you tell that stone and onset belong together?
2. How would you build the groups with no cleverness at all? Show `compare`, then step through it.
3. Why is it enough to compare a word with the first word of a group?
4. What did each cross cost, and what did it tell you? How many could there be for 10,000 words with no anagrams?
5. When you shuffle a word's letters, what changes and what stays the same?
6. What could you do to stone and to onset so that both come out as the same string?
7. Show `sorted`, then step through it. How many groups does each word look at now?
8. Why can't two words that aren't anagrams get the same key?
9. Could the key just list which letters a word has? Show `which-letters`, then step through it. What did the key forget?
10. Show `every-copy`, then step through it on the same words. What did sorting keep that the last key lost?
11. So what must a key hold, and can you work it out without sorting?

## Traps

- **Matching on which letters appear.** Ask: "Are aab and ab anagrams? Does your key tell them apart?" Let them run `repeat-letters-trap`.
- **Dropping words that have no anagram.** Ask: "Where does a word go when nothing matches it?" Let them run `singleton-trap`.
- **A count key with no separator.** Ask what the counts 11 and 0 look like when joined, and then 1 and 10. Let them run `count-key-collision`.
- **Forgetting the empty word.** Ask what key an empty word gets, and whether two empty words share it. Let them run `empties-and-a-letter`.

## Prerequisites

- Maps from a key to a list of values, and what a lookup costs.
- Sorting the letters of a string.
- Counting letters with one counter for each letter.
