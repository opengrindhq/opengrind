## Pattern

Build a number one digit at a time while reading a sequence once from left to right.

## Key insight

A new bit takes the ones place, and every bit before it moves one place left. Moving left one place doubles their value. So the value so far is doubled, and then the new bit is added. No count of the nodes is needed.

## Questions that lead there

1. Show `question`. What are the bits 1, 1 worth as a binary number? And 1, 1, 0?
2. What decides how much one bit is worth: the nodes before it, or the nodes after it?
3. You are on the head and can't see the rest. How could you find out what its place is worth? Show `by-place`, then step through it.
4. How many times did that read each node? What did it have to know before it could add anything?
5. Suppose the bits read so far were the whole list. What number would you have after 1, 1?
6. One more bit is written on the right. Which place does it take, and where do the earlier bits go?
7. What does that move do to the value they had?
8. So what do you do with each node? Show `build-up`, then step through it. Ask where the head's bit sits in each row.
9. What should the value be before the first node, and why?

## Traps

- **Starting at one.** Ask what the value is before any bit has been read. Let them run `only-zero`.
- **Making the head worth the least.** Ask which end of the list has the largest place. Let them run `head-first-trap`.
- **Stopping at a zero.** Ask what a zero does to the bits before it. Let them run `zero-in-middle`.
- **Adding the bits without doubling.** Ask whether every one is worth the same. Let them run `all-ones`.
- **One place too many when counting.** With the count as the head's power of two, every place is doubled. Ask how many nodes come after the last one. Let them run `only-one`.

## Prerequisites

- Linked lists and a single pass over them.
- Place values in binary: 1, 2, 4, 8 and so on, from the right.
