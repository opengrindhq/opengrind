## Pattern

A sorted list where one test flips from false to true exactly once. Find the flip point instead of checking every position.

## Key insight

Walk the list from the top in your head. As the position moves right, the citations go up and the papers left go down, so "citations at least papers left" can only switch on once. A search for the switch point then needs only a few checks.

## Questions that lead there

1. Pick a position. How many papers are from there to the end, and how many citations does that paper have?
2. Does the answer change if you move the position one step right? Which way?
3. So at which positions does the test pass? Is that a block at one end or scattered?
4. If you knew the first passing position, how would you read off the h-index?
5. How many checks would you need to find that position in a list of 100,000 papers?

## Traps

- **Strict comparison.** A paper with exactly as many citations as papers left counts. Let them run `three-equal`.
- **Comparing with the position.** The position counts from the start; the paper count counts to the end. Let them run `four-cited`.
- **Forgetting the zero answer.** When no position passes, the answer is 0. Let them run `all-zero`.

## Prerequisites

- Reading a sorted list and its position numbers.
- Halving a range of positions and keeping the half that holds the answer.
