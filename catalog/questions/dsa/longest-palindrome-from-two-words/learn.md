## Pattern

Interval dynamic programming: a table with a cell for every stretch of the joined words, where only some cells may be the answer.

## Key insight

The palindrome's first letter is from `word1` and its last is from `word2`. That pair alone uses both words, so the letters between may come from either. Work out the longest palindrome in every stretch of the joined words once. Then the answer is the largest cell whose two ends match with one end in each word.

## Questions that lead there

1. Show `question`. Which word does the palindrome's first letter come from? Which word does the last come from?
2. Pick two equal letters, one from each word. Do the letters between still have to come from both words?
3. So how could you find the answer by trying pairs? Show `outer-pairs`, then step through it. At each match, ask what the letters between can make.
4. Two words of 1,000 letters have how many pairs? What is worked out again for each one?
5. What could you write down once, so every pair can read it?
6. Take one stretch. If its two ends match, which shorter stretch do you need? If they differ, which two?
7. Show `stretches`, then step through it. Before each step, ask whether the ends match and which cells it reads.
8. Why is the orange cell not an answer? Which later cell reads it?
9. Why must the bottom row be filled first?

## Traps

- **Returning the cell for the whole joined string.** Ask whether that palindrome uses both words. Let them run `palindrome-in-one-word`.
- **Matching letters only across the two words.** Ask whether two letters of the first word can sit in the middle as a pair. Let them run `example-4`.
- **Giving a single letter 0.** Ask what one letter alone in the middle adds. Let them run `match-inside`.
- **Filling the top row first.** Ask which row a cell reads, and whether it is filled yet. Let them run `example-1`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table built row by row.
- A palindrome: a string that reads the same forwards and backwards.
