## Pattern

Store the letters of every word in a shared structure, and keep a running count on each step, so that one walk answers both kinds of question.

## Key insight

A count of the stored copies that pass through a node answers any prefix question in one walk. A count of the copies that end at the node answers the whole-word question. Insert and erase must change the counts on every step of the path, not only the last one. Then the counts stay right after any mix of calls.

## Questions that lead there

1. If you keep a plain list, how many words must you read to answer one prefix question?
2. When you insert a word, which nodes on its path see one more word pass through?
3. Two copies of one word are stored, and one is erased. What should happen to the whole-word count, and what should happen to the prefix counts?
4. After you erase a word, which counts on its path have to go down?
5. How does a count of copies that end at a node differ from a count of copies that pass through it?
6. What does one call cost, in terms of the word length?

## Traps

- **Keeping one copy only.** A set stops counting repeats, so after one of two copies is erased, the word looks gone. Let them run `duplicate-then-erase`.
- **Stale prefix counts.** Erase lowers the count at the end but leaves the counts above it alone, so a prefix still counts the erased word. Let them run `erase-then-prefix-count`.
- **Counting only exact matches for a prefix.** A prefix question counts every stored copy that begins with it, not only the copies equal to it. Let them run `prefix-and-longer-word`.

## Prerequisites

- Dictionaries, or arrays indexed by a letter.
- Walking a path one step at a time.
