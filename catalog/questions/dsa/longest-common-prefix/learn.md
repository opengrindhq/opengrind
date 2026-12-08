## Pattern

Compare the words column by column, growing the shared beginning until some word stops matching.

## Key insight

The answer can only be as long as the shortest word, and it grows one letter at a time. As soon as one column fails, every longer answer fails too. So the first mismatch ends the search.

## Questions that lead there

1. What is the longest answer that is even possible? What limits it?
2. If position 3 matches everywhere, what do you know about position 4?
3. What should happen when a word is too short to have a letter in that column?
4. Do the first two words tell you the whole answer? What could a third word do?
5. What is the answer when the first word is empty?

## Traps

- **Only two words.** Ask: "What if the third word is shorter than the others?" Let them run `third-word-shorter`.
- **Only the first letter.** Ask: "Do all the words agree on the second letter too?" Let them run `prefix-is-word`.
- **Empty words.** Ask: "What does an empty word share with anything?" Let them run `empty-among`, and `empty-first` when the empty word leads the list.

## Prerequisites

- Strings and indexing a single letter.
- Why a stopping rule saves work when the rest of the answer cannot change.
