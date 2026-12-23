## Pattern

A sliding window that moves one word at a time, with a count of each word inside it. There is one window for each offset within a word length.

## Key insight

All words have the same length, so starts one word length apart cut the text in the same places. They share all their pieces but one, so one moving window can serve them all.

## Questions that lead there

1. Show `question`. How many letters long is a run that uses every word once?
2. For one start, how can you check the stretch without trying every order of the words? Show `every-start` and step to start 1.
3. Step to start 2. Which of its pieces have you cut before, and at which start?
4. So how many different ways are there to cut the text into pieces? What decides it?
5. Stay with the starts that cut alike. When you move from one to the next, which piece leaves and which one arrives? Show `offsets`, then step through it.
6. What should happen to the window when a piece is not one of the words?
7. What if a piece is a word, but the window now has it too often? Which pieces have to go, and which can stay?
8. When the window has as many pieces as the list has words, why is it surely a run?

## Traps

- **Emptying the window on a repeated word.** Ask: "Which pieces after the earlier copy are still good?" Let them run `repeat-keeps-tail`.
- **Checking only that each piece is a word.** Ask whether a word listed twice can be matched by one copy. Let them run `repeated-word-trap`.
- **Stopping one start early.** Ask for the last start that still has room for a run. Let them run `match-at-end`.
- **Walking only offset 0.** Ask whether a run can start in the middle of a piece cut from 0. Let them run `odd-start`.

## Prerequisites

- A sliding window over a list, with one end moving in and one moving out.
- Counting items with a hash map, and taking one off a count.
