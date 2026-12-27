## Pattern

Store each word's letters as a bitmask, count equal masks in a hash map, and look up every submask a puzzle allows.

## Key insight

Whether a word fits depends only on its set of letters. A puzzle allows just 64 sets, because its first letter is fixed and each of the other six is in or out. So look up 64 counts and never reread the words.

## Questions that lead there

1. Show `question`. When does a word fit a puzzle? Which letter is special?
2. How would you count with no cleverness at all? Show `check-words`, then step through it.
3. In that picture, why does head fail? Why does gaff fail?
4. How many checks is that for 100,000 words and 10,000 puzzles?
5. Can face and cafe ever get different answers? What about a word that repeats a letter?
6. So what is the least we need to keep about each word? Show `count-sets`, then step through it.
7. Take one puzzle. Which letter must be in the set? How many choices do the other six letters give?
8. Which sets do we look up, and what do we add? Show `look-up-sets`, then step through it.
9. How do we get from one set to the next without listing them by hand? Show `next-set` one row at a time.
10. After which set should the loop stop, and why must that set be looked up first?

## Traps

- **Forgetting the first letter.** The loop looks up each set of the other six letters without adding the first one. Ask: "Which letter does every valid word have?" Let them run `missing-first-letter`.
- **Stopping too early.** A loop that ends when the set is empty never looks up the first letter by itself. Let them run `same-puzzle-twice`.
- **Counting different words only.** Every copy counts. Let them run `duplicate-words`.
- **Taking one off and keeping the extra letters.** Without the AND, sets with letters from outside get in, and some sets come up more than once. Let them run `example-4`.
- **Rereading the words for each puzzle.** It is correct but far too slow. Let them run `many-words`.

## Prerequisites

- Hash maps that count.
- Binary numbers, and the bitwise operations AND, OR and shift.
- Why six yes-or-no choices make 64 combinations.
