## Pattern

One pass that looks at each candidate removal's first point of difference, and commits to the first good one.

## Key insight

Every candidate has the same length. So the first place where two candidates differ decides which one is bigger. Removing a digit that has a bigger digit after it moves that bigger digit into the gap, so the first such digit is always the right one to remove.

## Questions that lead there

1. Every removal leaves the same number of digits. So how do two results compare?
2. Take two chosen digits. Which place do their results first differ at?
3. What lands in that place if you remove the left one? What if you remove the right one?
4. So if the digit right after a chosen digit is bigger, what does removing it gain?
5. When no chosen digit has a bigger digit after it, which removal keeps the largest digits in front?

## Traps

- **Always taking the first one.** Ask what the first 9 of a number does when the digit after it is smaller. Let them run `first-is-worse`.
- **Always taking the last one.** Ask what the first 1 of a number does when the last 1 goes. Let them run `last-is-worse`.
- **Falling back to the first one.** Ask what happens when no digit has a bigger digit after it. Let them run `no-rise-drop-last`.
- **Keeping the wrong one of two equal ends.** Ask which removal keeps the bigger digit in front. Let them run `no-rise-two-equal-ends`.

## Prerequisites

- Comparing strings one character at a time.
- Scanning a string once and remembering a position.
