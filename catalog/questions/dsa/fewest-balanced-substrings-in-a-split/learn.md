## Pattern

Dynamic programming over prefixes. The fewest pieces for a string come from one balanced last piece and the best answer for the letters in front of it.

## Key insight

Grow each piece one letter at a time. It is balanced exactly when the number of different letters, times the largest count, equals its length.

## Questions that lead there

1. Show `question`. What makes a piece balanced? Is a single letter always balanced?
2. How would you cut the string with the first idea that comes to mind? If they say "take the longest piece", show `longest-first`, then step through it.
3. Why did the longest first piece cost more here?
4. Every plan has a last piece. If you knew the fewest pieces for the letters in front of it, what would the whole plan take?
5. Which places could the last piece start at? Show `last-piece`, then step through it.
6. Where does box 3 get its 2, and why do the two ways of reaching it tie?
7. How many letters does this count for a string of 1,000 letters? Which counts are done again and again?
8. `aa`, `aab` and `aaba` start at the same place. What changes from one to the next?
9. Without looking through every count, how could two numbers tell you a piece is balanced? Show `full-block`, one stage at a time.
10. Show `grow`, then step through it. Why is the box in front of each new start already final?

## Traps

- **Taking the longest balanced piece first.** Ask what the rest looks like once both front letters are gone. Let them run `greedy-trap`.
- **Checking only that the length divides evenly.** Ask for the counts of three a's and one b. Let them run `three-a-one-b`.
- **Comparing the largest count with the number of different letters.** Ask whether one letter, twice, is balanced. Let them run `double-letter`.
- **Keeping the counts from the last start.** Ask what the piece holds when a new start begins. Let them run `block-then-letter`.

## Prerequisites

- Counting letters in an array of 26 numbers.
- Nested loops over every start and end.
- Building an answer from the answers to smaller inputs.
