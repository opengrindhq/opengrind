## Pattern

Turn ordering facts into arrows between letters, then place letters that nothing unplaced points at.

## Key insight

Two neighbouring words give at most one fact: their first different letters, the earlier word's first. Counting the arrows into each letter shows at once which letters are free, and a letter caught in a loop never gets free.

## Questions that lead there

1. Show `question`. What do the sorted words tell you, and what don't they tell you?
2. Take `ca` and `cd`. Which letter must come first, and how do you know?
3. Do the letters after the first difference say anything? Do two words that are not neighbours?
4. Show `facts`, then step through it. What happens with `a` and `ad`, and with `ab` and `da`?
5. Which letter can safely go first in the alphabet? Show `rescan`, then step through it.
6. What work does every round of that search repeat?
7. What could you keep for each letter so you never search again? Show `take`, then step through it.
8. When does a letter's count drop to zero, and what does that mean?
9. What if the words disagree, so two letters each must come before the other? Show `stuck`, then step through it.

## Traps

- **Reading past the first difference.** Ask what the second letters of ab and da say. The facts picture crosses them out.
- **A longer word before its own start.** Ask whether abc may come before ab. Let them run `prefix-trap`.
- **Arrows drawn backwards.** Ask which letter must come first in ab then ac. Let them run `reverse-trap`.
- **Returning the letters left over.** Ask whether any order can put d before b and b before d. Let them run `loop-left-over`.
- **Forgetting letters in no word.** Ask where e goes in the fourth example.

## Prerequisites

- Comparing two strings letter by letter.
- Storing a graph of arrows as a list of the letters each one points at.
- Counting how many arrows point into each node.
