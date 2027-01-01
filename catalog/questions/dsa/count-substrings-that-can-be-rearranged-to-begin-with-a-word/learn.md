## Pattern

Count the valid substrings by where they start. A sliding window finds the first end that works for each start, and one sum counts the rest.

## Key insight

Order doesn't matter, only how many copies of each letter there are. Once a substring holds enough, every longer one from the same start does too. And the first end that works never moves left when the start moves right. So one window, moving only forward, settles every start.

## Questions that lead there

1. Show `question`. Is the substring xyz valid? Put its letters in an order that begins with yx.
2. So do you ever need to try the orders? What must a substring hold?
3. How would you count the valid ones with no cleverness at all? Show `every-substring`, then step through it.
4. How many substrings is that for a million letters?
5. Look at one row. Once a cell is green, why does the row stay green?
6. So if `word1` has 6 letters and a row turns green at end 3, how many substrings does that row add?
7. Now compare each row with the one above it. Can its first green cell be further left? Why not?
8. When the start moves on, one letter leaves. When does the window still work, and when must it grow?
9. How could you know that without comparing all 26 counts each time? What one number would tell you?
10. Show `moving-window`, then step through it. At each step, ask what the leaving letter does to the missing count.
11. At start 4 nothing is left to read. Why can't any later start work?

## Traps

- **Checking only which letters are present.** Ask how many copies of a the word aa needs. Let them run `trap-double-letter`.
- **Lowering the missing count for every letter.** Ask whether a letter the second word doesn't need pays for anything. Let them run `min-size-no-match`.
- **Counting one substring for each start.** Ask what happens to a valid substring when it grows by one letter. Let them run `duplicates-run`.
- **Adding the window's length.** The sum counts the ends still ahead, not the letters inside. Let them run `typical-aab`.
- **Forgetting to raise the missing count.** When a needed letter leaves, the window owes it again. Let them run `example-2`.
- **A 32-bit total.** A million letters can give an answer near 500 billion. Let them run `large-one-letter`.

## Prerequisites

- Counting letters in an array of 26 slots.
- A single pass with a running total.
- Counting the positions from `p` to the last one: in a string of `n` letters there are `n - p`.
