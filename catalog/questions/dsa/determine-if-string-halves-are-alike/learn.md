## Pattern

Counting: read the input once and keep one count for each part, then compare the counts.

## Key insight

Only the number of vowels in each half matters, not which vowels they are. A letter's position says which half it belongs to. So one pass with two counts is enough.

## Questions that lead there

1. Show `question`. How many vowels are in each half? Are the halves alike?
2. Can two halves with different letters be alike? Try the first example.
3. So what must we remember about each half, and what can we forget?
4. Reading from left to right, how does a letter's position tell you its half?
5. What happens to the counts when the letter is not a vowel?
6. Show `count-halves`, then step through it. Before each step, ask which count will change.
7. At the end, what do you compare?
8. What is the last position of the first half? Show `one-early`, step through it, and ask where the lost vowel should have gone.

## Traps

- **Counting only lower case vowels.** Ask whether A and I are vowels in the statement. Let them run `upper-vowels`.
- **Stopping the first half one letter early.** Ask which half the letter just before the middle belongs to. Let them run `split-matters`.
- **Comparing the vowels themselves.** Ask whether the halves need the same vowels, or only as many. Let them run `example-1`.
- **Counting y as a vowel.** Ask which five letters the statement lists. Let them run `example-3`.

## Prerequisites

- Reading a string by position, starting at 0.
- Keeping a count in a loop.
