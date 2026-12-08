## Pattern

Read the string once, deciding for each letter whether it stays or cancels with the letter before it.

## Key insight

A removal only ever joins two letters that were already next to the removed pair. So the only new pair that can form is between the letter on top of the kept letters and the letter arriving now. Keep what you have not removed in order, and the newest pair is always at the top.

## Questions that lead there

1. Write out `XABCDY` by hand. After you remove the AB, which two letters touch?
2. Could those two letters form a pair? What happens to the letters around them after that?
3. Which letter can form a pair with the new one arriving, without looking anywhere else?
4. How can you keep track of the letters you have kept so that the most recent one is easy to reach?
5. What do you do with the new letter when it forms a pair, and when it does not?

## Traps

- **Skipping a pair and moving on.** `cabd-chain` shows it: the A and B go, but the C and D should go too.
- **Counting the pairs in the original string.** `cabd-chain` shows the count misses the pair that forms after the first removal.
- **Missing a chain of both kinds.** `cd-inside-ab-inside-cd` needs a CD, then an AB, then another CD, each found only after the one inside it is gone.
- **Checking the wrong neighbour.** `aacdbb-chain` fails when a new letter is compared with the first kept letter instead of the most recent one.

## Prerequisites

- Strings and reading them one character at a time.
- Stacks: push, pop, and reading the top.
