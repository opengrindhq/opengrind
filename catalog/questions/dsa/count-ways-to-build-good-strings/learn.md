## Pattern

Count the ways to reach a size. Split them by the last piece added, and count each smaller size once.

## Key insight

Every string that isn't empty has exactly one last block. So the count for a length is the count one zero block back plus the count one one block back, for each block that fits. Every shorter length is asked about again and again, so work it out once and keep it.

## Questions that lead there

1. Show `question`. Can you build a string of length 6? One of length 7? Is there more than one of each?
2. Show `last-block`, the strings of length 7 first. How could you sort them into two groups without missing any? Now show the two groups. What is left when you cover the last block?
3. Why can't a string be in both groups?
4. How many strings have length 0? What about a length shorter than both blocks?
5. Show `take-off` and step through it. What does a green circle count, and what does a red one count? In the last step, which lengths were worked out more than once?
6. If you kept one count for each length, in which order would you fill them, and why?
7. Show `boxes` and step through it. Before each step, ask which boxes the next one reads. Which boxes does the last step add?
8. The counts can be huge. Where do you take the remainder, and why is that safe?

## Traps

- **Leaving out the lowest length.** Ask: "Is a string of length exactly low a good string?" Let them run `low-only-trap`.
- **Returning only the count for the longest length.** Ask: "If high is 2 and low is 1, does a string of length 1 count?" Let them run `high-only-trap`.
- **Looping over the blocks outside and the lengths inside.** Every zero block is then placed before any one block, so other orders go missing. Let them run `example-4`.
- **Forgetting the remainder.** Ask how big the count gets for the longest strings. Let them run `mod-wrap`.
- **Starting length 0 with a count of 0.** Every other count then stays 0. Let them run `min-one`.

## Prerequisites

- Recursion with a base case.
- Filling a list from left to right, where each entry reads earlier ones.
- Taking a remainder after each addition.
