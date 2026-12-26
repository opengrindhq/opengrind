## Pattern

Greedy: spend each flip where it gains the most, then settle the spare flips by whether their count is odd or even.

## Key insight

Flipping `x` changes the sum by `-2x`, so the negatives farthest below zero go first. Once no negative is left, two flips of the same number cancel. If one flip is still left over, spend it on the smallest number of the list as it is now.

## Questions that lead there

1. Show `question`. If you flip one number, how much does the sum change?
2. Which single flip would you make first, and why?
3. How would you use all the flips with no cleverness at all? Show `scan-each-flip`, then step through its first two flips.
4. No negative is left, but three flips are. What do you do now? Step through the rest.
5. Which number did the last three scans find? What did two of those flips do to each other?
6. So what do 100 spare flips cost? What about 101?
7. If the list were sorted once, which scans could you skip? Show `pair-off`, then step through it.
8. Which number pays for the last flip? Is it still the first one in the sorted list?
9. What changes when there are fewer flips than negatives?

## Traps

- **Ignoring the spare flips.** Every flip must be used, so an odd one left over still costs something. Let them run `positive-with-odd-k`.
- **Flipping the first number again.** After the flips, the first number of the sorted list may be a large one. Let them run `large-negative-small-positive`.
- **Flipping negatives in the order given.** When flips run out, the wrong negatives may have been turned up. Let them run `few-flips-any-order`.
- **Charging for a flip when there is a zero.** A spare flip can go to the zero for free. A version that flips the first number again gets this wrong on `has-zero-odd-k`.

## Prerequisites

- Sorting a list, and a single pass over it.
- Telling odd from even with a remainder.
