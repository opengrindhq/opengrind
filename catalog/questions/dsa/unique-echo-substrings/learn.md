## Pattern

Fix the length of one copy, then scan once and count matches in a row. Give each echo found a rolling hash, so a set can tell repeats apart.

## Key insight

Two copies sit side by side exactly when that many letters in a row each match the letter one copy-length later. So one comparison for each letter finds every echo of that length.

## Questions that lead there

1. Show `question`. Which echoes are here, and why is the answer 2 and not 3?
2. How would you find them all with no cleverness? Show `every-start`, then step through it.
3. Step to the second echo. Why does the set not grow?
4. For 2,000 letters, how many cells are there? How many letters might one cell compare?
5. Stay on half 2 and move the start by one. Which comparisons are new, and which did you just make?
6. In an echo with half 2, which letter must letter 0 match? And letter 1?
7. So how many matches in a row do you need? Show `in-a-row`, then step through the row for half 2.
8. The count is 1, then the next letters differ. What must happen to the count, and why?
9. In the row for half 1 the count reaches 2. What does a count above the half tell you?
10. The echo is found. What does it cost to put its text in the set?
11. You know the number 5273 and the number 52. How do you get 73? Show `one-number`, then step through it.
12. Two different echoes might get the same number. What would you do about it?

## Traps

- **Stopping one start early.** Ask where the last echo ends in xabab. Let them run `echo-at-end`.
- **Keeping the count across a mismatch.** Ask what the letters in the middle say about the copy. Let them run `example-4`.
- **Clearing the count after an echo.** Ask whether another echo can start one letter later. Let them run `example-1`.
- **Counting places, not different echoes.** Ask how many times zz appears in the text, and how many times it counts. Let them run `example-2`.
- **Adding up letter codes as the number.** Ask what anan and nana would each add up to. Let them run `example-1`.
- **One small wrap-round number.** Two different echoes can clash. Ask how a second one helps.

## Prerequisites

- Strings and substrings.
- A set, and why it keeps equal items once.
- Remainders, as in clock arithmetic.
- Prefix sums, at least the idea of subtracting the part in front.
