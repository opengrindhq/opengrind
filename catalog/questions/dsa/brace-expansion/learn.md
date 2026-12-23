## Pattern

Build every combination of choices by growing a list: one place at a time, every partial word takes every option.

## Key insight

A group offers the same options whatever came before it. So it multiplies the words so far by its number of options, and a plain letter multiplies them by one.

## Questions that lead there

1. Show `question`. How many letters does each word have, and which places give you a choice?
2. How would you list the words for exactly two groups? Why does that plan fail when you don't know how many groups there are?
3. Suppose you hold every word for the part you have read. The next character is a plain letter. What happens to each word, and to the number of words?
4. Now the next thing is a group of two options. What does one word turn into? What do all of them turn into?
5. Does it matter which letters a word already has when it takes an option?
6. What list should you begin with, so that the first place needs no special case?
7. Show `grow`, then step through it. Which steps make words split, and which don't?
8. Pick any word in the last column. How many paths lead to it? What does that say about missing words and repeats?
9. Before the last step, are the words in the order the question wants? What decides the order they are in?
10. How would you work out the number of words before building any?

## Traps

- **Not sorting.** Ask: "What order do the options come out in, and what order does the question ask for?" Let them run `unsorted-options`, then `unsorted-two-groups`.
- **The tail.** Ask: "What happens to letters after the last closing brace?" Let them run `trailing-letter`, then step through the picture to the letter after the last group.
- **Beginning with an empty list.** Ask: "If there are no words yet, what is there to add the first letter to?" Let them run `one-letter`: the list stays empty for ever.

## Prerequisites

- Strings and indexing, and finding the closing brace after an opening one.
- Loops inside loops, and building a new list from an old one.
