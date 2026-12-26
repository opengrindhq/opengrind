## Pattern

A walk from the left that counts one kind of character and stops at the k-th one.

## Key insight

Each space ends one word, so the k-th space comes right after the k-th word. Everything before that space is the answer. The last word has no space after it, so if there is no k-th space, the whole sentence is the answer.

## Questions that lead there

1. Show `question`. Which part of the sentence is returned, and where in the sentence is it?
2. Say you split the sentence into a list of words and join the first k again. How much gets copied when k is 1?
3. Show `space-ends-word`. Code reads one character at a time. What tells it that a word has ended?
4. Step to the orange spaces. Which space comes right after word 2? And after word k?
5. Show `walk`, then step through it. Before each step, ask: will `count` change?
6. At the last step, why is it safe to leave the grey boxes unread?
7. Step to the end of `space-ends-word`. Which word has no space after it? What does that mean when k is the number of words?
8. Show `whole`, then step through it. How high does `count` go, and what should be returned?
9. Show `early`, then step through it. Which word does the space it stops at end, and which word is lost?

## Traps

- **Stopping one space early.** Ask: "Which word ends at the space where you stop?" Then let them run `first-only`. There k is 1, the loop never stops at a space, and the whole sentence comes back.
- **Dropping the last letter when k is the number of words.** Ask: "The walk ended on a letter. Is that letter part of the answer?" Let them run `example-3`.

## Prerequisites

- Reading a string one character at a time, by position.
- Counting in a loop.
- Taking the part of a string before a position.
