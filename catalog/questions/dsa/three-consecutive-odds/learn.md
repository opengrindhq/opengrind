## Pattern

A single pass over the list with one count, which grows on an odd number and goes back to zero on an even one.

## Key insight

Only the length of the odd run that ends at the current number matters. An even number ends that run, and nothing before it can help again.

## Questions that lead there

1. Show `question`. Which numbers here are odd, and which three of them make the answer true?
2. How would you check this with no cleverness at all? Show `every-triple`, then step through it.
3. Which rows of the grid never had a chance, whatever numbers they held?
4. How many sets of three sit side by side in a list of 1,000 numbers?
5. You have just read an even number. Which of those sets can you forget?
6. You have just read an odd number. What must you remember about the numbers before it?
7. So what is the one number to keep, and how does each box change it? Show `one-count`, then step through it.
8. When can you stop early?
9. What if there are many odd numbers, but never three in a row? Show `never-three`, then step through it.

## Traps

- **Counting every odd number.** Ask: "What should an even number do to your count?" Let them run `split-odds`.
- **Stepping two places at a time.** Ask which starts the loop never looks at. Let them run `skips-by-two`.
- **Returning false at the first even number.** Ask whether a run can start after it. Let them run `run-at-end`.
- **Asking for odd numbers that go up by two, such as 1, 3, 5.** Ask what the statement says about their order. Let them run `example-4`.

## Prerequisites

- Odd and even, using the remainder after dividing by 2.
- One loop over an array.
