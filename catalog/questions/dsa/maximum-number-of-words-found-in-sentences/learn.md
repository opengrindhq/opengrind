## Pattern

A running maximum. Give each sentence a number, and keep only the biggest one so far.

## Key insight

Every space has exactly one word right after it, and only the first word has no space before it. So a sentence has one more word than it has spaces. Counting one character replaces building a list of words.

## Questions that lead there

1. Show `question`. Which row has the most words? How did you count them?
2. What is the most direct way for code to count the words of one sentence?
3. Show `split-lists`, then step through it. What do we use from each list, and what do we throw away?
4. Show `one-more` at its first stage. What stands between two neighbouring words?
5. Step through `one-more`. What comes right after every space? Which word is left over?
6. So how many words does a sentence with no spaces have?
7. Once a count is beaten, will you ever need it again? What do you have to remember?
8. Show `count-gaps`, then step through it. Before each step, ask: will the orange line move?
9. The second sentence has the most characters. Why doesn't it win?
10. What should the most so far be before any sentence is read? Why is that safe here?

## Traps

- **Forgetting to add one.** Ask: "How many spaces does a one-word sentence have?" Let them run `single-word`.
- **Picking the sentence with the most characters.** Ask: "Does a long word make a sentence have more words?" Let them run `longest-chars-trap`.
- **Stopping one sentence early.** Ask: "Which sentence does your loop read last?" Let them run `skip-last-trap`.

## Prerequisites

- Looping over a list and over the characters of a string.
- Counting how often one character appears.
