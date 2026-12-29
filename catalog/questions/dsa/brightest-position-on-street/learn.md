## Pattern

Sweep line: write down where the count changes, then add the changes up from left to right.

## Key insight

Each lamp changes the count in only two places. It adds one at its first lit spot and takes one away just past its last. Adding the changes in order gives the count at every spot.

## Questions that lead there

1. Show `question`. How would you count the lamps that light one spot?
2. Walk from left to right. Where can the count go up? So which spots could be the answer?
3. Show `count-each`, then step through it. How many questions does each step ask?
4. How many questions is that for 100,000 lamps?
5. Look along one lamp's row. In how many places does this lamp change the count?
6. Say its light reaches up to spot 7. Is spot 7 lit? So where does the count go down?
7. Show `write-changes`, then step through it. What happens at spot 6?
8. How do you get the count at a spot from the changes alone? Show `walk`, then step through it.
9. Two spots have the same count. Which one do we keep, and what in the code makes sure of it?

## Traps

- **Taking a lamp away at its last lit spot.** Ask: "Is that spot still lit?" Show the picture of the lamp turned off too soon, then let them run `touching-trap`.
- **Replacing the answer on a tie.** Ask which of two equal spots comes first. Let them run `gap-by-one`.
- **Checking only the spots where lamps stand.** Ask where the light begins. Let them run `nested-lamps`.
- **Skipping spots below zero.** Ask how far left a lamp at 0 can reach. Let them run `negative-reach`.
- **Adding the changes in the order of the lamps.** Ask what the count means if a later spot is added first. Let them run `shuffled-lamps`.

## Prerequisites

- Sorting, and going through a list in order.
- A hash map from a spot to a number.
- A running total.
