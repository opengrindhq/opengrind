## Pattern

Group the indices by value once, in the constructor. Then each pick is one lookup and one fair draw.

## Key insight

Every match fills exactly one slot in its value's group, so drawing a slot uniformly is a fair choice among the matches. The list never changes, so the groups are built only once.

## Questions that lead there

1. Show `question`. Which answers would be right for the first call? What does "equally likely" ask for over a thousand such calls?
2. Suppose you walk the list and keep only one answer. The first match takes it. How often should the second match take it over?
3. And the third? Show `shares`, one row at a time. Where do the third match's walks come from?
4. How would you code a chance of one in three? Show `scan`, then step through it.
5. What if every later match flips a coin instead? Show `coin-flip`. Which index comes back too often?
6. How many numbers do 10,000 picks read when the list has 20,000? Which part of that work is the same every time?
7. What could the constructor keep so that a pick never walks the list? Show `group`, then step through it.
8. You have the group for the target. How do you choose from it, and why is that fair? Show `pick`, then step through it.
9. What does the constructor cost now, and what does each pick cost?

## Traps

- **Always answering the first match.** Ask what a thousand calls for one value should look like. Let them run `many-picks-same-value`.
- **Taking over on a coin flip.** Ask what chance the third match should have, and whether a fair flip gives it that. Let them run `many-picks-same-value`.
- **Scanning on every call.** Ask how many numbers 10,000 calls read on a list of 20,000. Let them run `random-stream-big`.
- **Returning the slot, not the index.** In `example-4`, ask what slot 1 of the group for 4 holds.

## Prerequisites

- Hash maps from a key to a list.
- Drawing a random whole number in a range.
- What it means for several outcomes to be equally likely.
