## Pattern

One pass over a list, where each entry turns the previous running value into the next, and some of those values join the answer.

## Key insight

A running value needs only the one before it and the current entry. So hold on to it, and nothing earlier has to be worked out again.

## Questions that lead there

1. Show `question`. What stands in for the previous running value at position 0? What is the first running value?
2. How would you get the running value at position 2 with no cleverness at all?
3. Show `start-over`, then step through its first six steps. Which steps gave a new number?
4. Finish the picture. How many steps would 100,000 entries take this way?
5. Look at the last two rows. What does the lower row do that the upper one didn't?
6. So which number from the upper row does the lower one need?
7. Show `use-previous`, then step through it. What do the crossed-out cells save?
8. The running value 5 stays out of the answer. Does the next step still need it?
9. Which number is compared with `k`, the total or its remainder? Show `compared-too-early`, then step through it.

## Traps

- **Returning the entries themselves.** Ask: "Which numbers should come out, the entries or the ones the rule makes?" Let them run `raw-values-trap`.
- **Using a strict less-than.** Ask what the statement says about a running value exactly equal to k. Let them run `equal-threshold`.
- **Comparing before the remainder.** Ask which number the task asks about, the total or its remainder. Let them run `modulo-trap`.
- **A 32-bit total in C++ or Java.** Ask how large an entry times a running value can get. Let them run `value-limits-small`.

## Prerequisites

- Loops over a list, and the remainder of a division (`%`).
- Following a rule by hand for a few steps.
