## Pattern

Do the expensive work once, in the constructor, and make each call a cheap, fair choice.

## Key insight

Every matching index is one entry in a list, so choosing uniformly from that list gives each match the same chance. Keeping the indices grouped by value makes each call independent of the rest of the array.

## Questions that lead there

1. If each call scans the whole array, how many numbers do 10,000 calls touch?
2. What could you compute once in the constructor that each call would otherwise repeat?
3. For one target, what does the set of indices you need look like?
4. If you have that set, how do you choose from it so that every index is equally likely?
5. Why is a uniform choice from a list the same as a fair choice among the matches?
6. What would a fixed chance for each later match do to the chance of the first match?

## Traps

- **Always answering the first match.** Ask what a thousand calls for one value should look like. Let them run `many-picks-same-value`.
- **Replacing on a coin flip.** Ask what chance the third match should have, and whether a fair flip gives it that. Let them run `many-picks-same-value`.
- **Scanning on every call.** Ask how many numbers 10,000 calls touch on 20,000 values. Let them run `random-stream-big`.

## Prerequisites

- Hash maps from a key to a list.
- Uniform random choice from a list.
- Thinking about how a fair choice among equal items can be checked by counting.
