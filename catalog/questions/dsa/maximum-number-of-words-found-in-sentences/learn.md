## Pattern

A list of strings where each string gets a small score, and the answer is the best score across the list.

## Key insight

Words are separated by single spaces, so the number of words is one more than the number of spaces. That turns the job into counting one character, and keeping the best count across the sentences.

## Questions that lead there

1. How is the number of words in a sentence related to the spaces in it?
2. How many words does a sentence with no spaces have?
3. What do you need to remember as you go through the list?
4. Which sentences does your loop have to look at?
5. Does the sentence with the most characters always have the most words?

## Traps

- **Measuring characters.** Ask: "Does a long word make a sentence have more words?" Let them run `longest-chars-trap`.
- **Stopping one sentence early.** Ask which sentences the loop reaches when it runs to the second-to-last one. Let them run `skip-last-trap`.

## Prerequisites

- Looping over a list and keeping a running best.
- Counting characters in a string.
