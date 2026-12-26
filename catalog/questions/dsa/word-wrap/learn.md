## Pattern

One-dimensional dynamic programming: cut a row into pieces by trying every first piece, with the boxes filled from the end.

## Key insight

Every arrangement starts with some first line. The words after it are the same question with fewer words, and their least cost is already worked out. So add the line's unused space cubed to that, for every first line that fits, and keep the smallest total.

## Questions that lead there

1. Show `question`. How much of the line do "see" and "a" take together? What does that line cost?
2. The order is fixed. So what is left to choose?
3. What would you try first? If they pack each line full, show `fill-up`, then step through it.
4. The total was 126. Which word would you move to get 66, and why does that help?
5. How many ways are there to split `n` words into lines? What work do those splits repeat?
6. Look only at the first line. Which word must it start with? Which words could it end on?
7. Once you pick its last word, what do you need to know about the words after it?
8. Which box can you fill with no other box to help? So in which order do you fill them?
9. Show `first-line`, then step through box 2 and box 1. Where does each number in the sum come from?
10. At box 0, the full line costs nothing and still loses. What did it leave behind?
11. Why can we stop as soon as the line is too long?

## Traps

- **Packing every line full.** Ask: "What does the next line look like after that?" Let them run `greedy-trap`.
- **Forgetting the space between words.** Ask how long a line with "aa" and "bb" is. Let them run `spacing-trap`.
- **Making the last line free.** Here every line pays, the last one too. Let them run `decreasing-widths`.
- **Stopping when the total stops improving.** A longer line may still win, so stop only when the words don't fit. Let them run `tight-fit`.
- **Stopping when the line is exactly full.** A line may use its whole width. Let them run `hello-world`.

## Prerequisites

- Arrays and nested loops.
- Keeping answers to smaller questions and building on them.
