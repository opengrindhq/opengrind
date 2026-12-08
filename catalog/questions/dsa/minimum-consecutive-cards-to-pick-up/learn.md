## Pattern

For each card, look back at the nearest earlier card with the same value. That pair gives the shortest run that ends at this card.

## Key insight

For a card, the run that ends there is shortest when it starts at the nearest earlier card with the same value. Only the last position of each value matters, so one pass with a table of last positions finds the answer.

## Questions that lead there

1. Which two cards give the shortest run? Do they have to be next to each other?
2. Imagine you are standing on one card. Which earlier card with the same value should you measure to?
3. If a value has appeared several times, which of its earlier cards matters for a card that comes later?
4. How much memory do you need to remember the last position of each value?
5. Does a run that starts at a later card ever beat one that starts earlier?
6. If there are no repeated values at all, what does the table look like at the end?

## Traps

- **Remembering the first copy.** Ask which earlier copy is closest to the card at the end. Let them run `first-copy-trap`.
- **Looking only at neighbours.** Ask whether matching cards must sit side by side. Let them run `adjacent-trap`.
- **Forgetting the plus one.** Ask how many cards a run from position 0 to position 1 holds. Let them run `two-nines`.

## Prerequisites

- Hash maps, or a direct table, for looking up a value.
- Counting the cards in a run from its first and last positions.
