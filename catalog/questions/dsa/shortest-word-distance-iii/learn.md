## Pattern

One pass over the list, remembering the latest place of each word, with a branch of its own for equal words.

## Key insight

When you reach one of the words, its nearest partner behind you is the latest place of the other word. When the two words are equal, it is that word's previous place. Older places are farther back, so they can be dropped.

## Questions that lead there

1. Show `question`. Both words are the same here. Which two places are closest?
2. How would you be sure, with no cleverness at all? Show `every-pair`, then step through it.
3. Why is a place never measured with itself?
4. How many measurements is that if all 100,000 words are the same?
5. Now take two different words, rain and sun. You are reading left to right and reach a sun. Which rain behind it is nearest?
6. So what do you need to remember as you read? Show `two-words`, then step through it.
7. A newer rain arrives. What happens to the older one, and to the pairs it was still in?
8. Now both words are moss again. With one branch for word1 and another for word2, what happens at each moss?
9. Which place should a new moss be measured to, and when should you record the new one? Show `same-word`, then step through it.

## Traps

- **Leaving equal words to the first branch.** Ask: "When does the second word ever get a place?" Let them run `equal-words-trap`.
- **Recording before measuring.** With equal words, a place is then measured to itself. Ask: "What gap do you get at the very first one?" Let them run `same-word-tight`.
- **Using only the first places.** Ask whether a later place could be closer. Let them run `first-occurrence-trap`.
- **Measuring only on reaching word2.** Ask: "What if word1 comes just after word2?" Let them run `middle-pair`.

## Prerequisites

- Walking a list once with an index.
- Keeping a running smallest value.
