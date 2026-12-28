## Pattern

Turn "almost equal" into "equal": hide one position at a time, then look for a repeat with a hash set.

## Key insight

Two different words differ at exactly one position when they read the same with that position starred out. So no pair has to be compared. We only have to notice a starred text that comes up twice.

## Questions that lead there

1. Show `question`. How would you check whether two of these strings are one letter apart?
2. How would you answer for the whole list with no cleverness? Show `every-pair`, then step through it.
3. How many pairs is that for 10,000 words? How many pairs does one comparison settle?
4. Put cap above cop. Which position differs, and what would you cover up to make them look the same?
5. If two different words look the same with one position covered, what do you know about them?
6. You don't know which position to cover. How many choices does one word have?
7. Show `hide-one`, then step through it. When all of a word's keys are new, what does that rule out?
8. Why can a match only happen inside one column?
9. Show `no-repeat`, then step through it. The keys a* and *a hold the same letter. Why must they stay different?
10. What would happen if the list held dog twice and we kept both?

## Traps

- **Cutting the letter out and leaving no star.** Then ab leaves b, and bc leaves b too, though they differ at both positions. Ask: "Which position did each b come from?" Let them run `same-hidden-text`.
- **Keeping repeated words.** The second copy finds the first copy's keys. Ask: "At how many positions do two equal words differ?" Let them run `equal-pair`.
- **Sorting and checking only neighbours.** A word that sorts in between can separate the pair. Ask: "If two words differ in the first letter, how far apart can sorting put them?" Let them run `sorted-neighbours-trap`.

## Prerequisites

- Strings, and building a new one with one letter replaced.
- Storing values in a set, and what a lookup costs.
