## Pattern

A greedy scan: read from the left, look at one neighbour, and take the first removal that gains.

## Key insight

Every result has the same length, so the first place where two results differ decides. When a copy goes, the next digit moves into its place. So a copy with a bigger digit right after it, a rise, gains there. The first rise is the best one to take out. With no rise, the last copy costs least.

## Questions that lead there

1. Show `question`. Which copies can go, and what does each one leave?
2. Every result has the same length. How do you tell which of two is larger?
3. Show `every-result`, then step through it. Which copy wins, and at which place is each comparison decided?
4. When a copy goes, what moves into its place? When is that good?
5. Do you need to build the whole result to know that? Show `first-gain`, then step through it.
6. At the step where the scan stops, why can no later copy do better? Why did the earlier copy lose?
7. What if every digit after a copy is equal or smaller? Show `no-gain`, then step through it.
8. How many digits does the scan read, and how much work did trying every copy take?

## Traps

- **Always taking out the first copy.** Ask: "What moves to the front if the first copy goes, and is it bigger?" Let them run `rise-after-a-flat-one`.
- **Always taking out the last copy.** Ask: "What could the first digit of 1213 become?" Let them run `last-is-worse`.
- **Falling back to the first copy.** Ask: "When no copy is a rise, which one costs least?" Let them run `no-rise-drop-last`.
- **Stopping at an equal digit.** Ask: "Does the number gain when an equal digit moves in?" Let them run `example-3`.
- **Reading past the end.** Ask: "What comes after a copy in the final place?" In Python or Java, let them run `decreasing-digits`.

## Prerequisites

- Comparing two strings of the same length, one character at a time.
- Scanning a string once and remembering a place.
