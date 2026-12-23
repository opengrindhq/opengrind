## Pattern

Backtracking: build each answer one choice at a time, and take a choice back before trying the next.

## Key insight

A word is one path of choices, one letter for each digit. The job at every digit is the same, so one function that calls itself does it for any number of digits.

## Questions that lead there

1. Show `question`. How many letters can the first digit stand for, and how many the second? So how many words?
2. How would you write it for exactly two digits? And for three?
3. Why can't you write one loop for each digit when the length isn't known?
4. Once the first digit has its letter, what job is left? How does it differ from the job you began with?
5. Show `one-letter-each`, then step through it. What does each line down stand for, and what does each box hold?
6. How does the search know a word is finished? What does it do with it?
7. After a finished word, where does the search go, and what does it change?
8. The whole search shares one word. What must happen to a letter before the next one goes in? Show `letter-stays`, then step through it: what does this version forget?
9. Pick any word of the answer. How many paths in the tree lead to it? What does that tell you about missing words and repeats?
10. What should come back when there are no digits, and what would your function do on its own?
11. How long can the answer get for `n` digits? Could any method take less time than writing it out?

## Traps

- **Empty input.** Ask: "What should come back when there are no digits to spell with?" Let them run `empty-digits` on a plan that starts with one empty word.
- **A missing letter.** Ask: "How many letters does the key 7 stand for?" Let them run `seven-alone` on a key table that keeps only three letters for 7.
- **The letter that stays.** Ask: "After you keep m, what does the word hold when n goes in?" Let them run `example-2` on a version that never takes a letter out, then step through its picture again.

## Prerequisites

- Lists and strings, and building a string one character at a time.
- A function that calls itself, and that each call waits while the call it made runs.
