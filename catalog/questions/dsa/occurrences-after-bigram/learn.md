## Pattern

Sliding window over a list of words: read three neighbours, decide, and move on by one word.

## Key insight

A pair is fixed by the place where it begins. So split the text into words and try each start that has two words after it. Whole words are compared, so a pair is never found inside a longer word.

## Questions that lead there

1. Show `question`. Which word would you return, and why does the second brace give nothing?
2. What do you compare: characters or whole words? How do you get a list of words?
3. Suppose a pair begins at place `i`. Which three words do you look at, and what do you do with each?
4. So how do you find every pair? Show `scan`, then step through it.
5. After you find a pair, how far does `i` move? Could the next pair share a word with this one?
6. Which starts have two words after them? Show `last-pair`, then step through it.
7. What if we searched the text as one string instead? Show `raw-text`, then step through it.
8. How much work does one pass take, and what takes the extra space?

## Traps

- **Finding a pair inside a longer word.** Ask: "Does your pair have to begin where a word begins?" Show the picture of the raw text, then let them run `inside-word-match`.
- **One start too many.** Ask: "What is the last place you read, and is it inside the list?" Show the picture of the text that ends with a pair, then let them run `bigram-at-end`.
- **Jumping past a pair.** Ask: "Can two pairs share a word?" Let them run `repeats-of-go`.
- **Fewer than three words.** Ask how many starts a text of one word has. Let them run `lone-word`.

## Prerequisites

- Splitting a string at its spaces.
- Reading a list by position.
- Stopping a loop before the end of a list.
