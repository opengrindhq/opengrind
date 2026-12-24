## Pattern

Simulation with a saved result for each state: a line's state is only the word it starts with.

## Key insight

A line depends only on its first word. Type one line for each possible first word, save where it leaves off and how many copies finish on it, and each line of the screen becomes one lookup.

## Questions that lead there

1. Show `question`. Which words go on the first line, and why does the third one not fit?
2. How would you count the copies by just following the rules? Show `type-words`, then step through it.
3. When `ccc` finishes a copy on line 2, where does the next `a` go?
4. How many words is that for one-letter words on 20,000 lines of 20,000 columns?
5. You are at the start of a line. What do you need to know to fill it? Does anything above it matter?
6. So how many different lines can there be for a sentence of three words? For 100 words?
7. If you typed each of those lines once, what would you save about it? Show `line-per-start`, then step through it.
8. Now the screen has seven lines. How do you count the copies without typing again? Show `walk-lines`, then step through it.
9. What does line 4 have in common with line 1?
10. How much work is it now, for the lines you type and for the walk?

## Traps

- **Forgetting the space.** Ask: "Two words side by side: how many columns do they take?" Let them run `no-space-room`.
- **Charging a space after every word.** Ask whether the last word on a line needs room after it. Let them run `exact-fill`.
- **Starting a new line after a copy ends.** Ask where the next word goes when there is still room. Let them run `copy-breaks-line`.
- **Counting a copy when it starts.** A copy counts when its last word is typed. Let them run `example-2`.
- **Saving yes or no for a line.** Ask how many copies one wide line can finish. Let them run `one-letter-lines`.

## Prerequisites

- Following a process step by step in a loop.
- Arrays, and using the remainder to wrap from the last index to the first.
