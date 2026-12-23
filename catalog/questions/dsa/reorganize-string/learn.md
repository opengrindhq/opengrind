## Pattern

Spreading out equal items with a greedy order: the item with the most copies goes first.

## Key insight

No letter can have more copies than half the places, rounded up. If the biggest pile fits, write the piles biggest first into every other place, then into the gaps. No letter can meet its own copy.

## Questions that lead there

1. Show `question`. Which letter is the hardest to keep apart from itself?
2. What goes wrong if we always take the smallest letter allowed? Show `smallest-first`, then step through it. Which pile should worry us?
3. So which letter should go first at each place? Show `most-left`, then step through it. Why does the grey pile have to wait?
4. Can every string be arranged? Show `stuck`, then step through it. What is left at the end?
5. How could you know that before placing anything? Cut the places into pairs. How many copies of one letter fit in one pair?
6. What does that say about the most copies a letter may have? Show `limit`, then step through it.
7. The common letter took every other place. Could the other letters carry on in the same order? Show `fill`, then step through it.
8. When a letter goes past the end and back to place 1, why can't it touch its own copy?

## Traps

- **Taking the smallest letter first.** Ask what the last copies of the most common letter will need. Let them run `alphabet-trap`.
- **Weaving two sorted halves.** Ask which letter sits on both sides of the cut. Let them run `halves-trap`.
- **Skipping the limit check.** Ask where the third a goes. Let them run `one-a-too-many`.
- **Assuming a pile must stay below half.** A letter exactly at the limit still fits. Let them run `example-2`.

## Prerequisites

- Counting letters with a table or a map.
- Filling a list two places at a time.
- What a greedy choice is: take the best-looking option now and never go back.
