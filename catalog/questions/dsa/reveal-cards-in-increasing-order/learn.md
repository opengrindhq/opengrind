## Pattern

Play the process on position numbers to learn the order they come up in, then deal the sorted values into that order. A queue plays the process.

## Key insight

A turn never reads the number on a card. So the order the positions come up in is the same for every deck of that size, and we can find it before placing a card.

## Questions that lead there

1. Show `question`. Play the routine on the second row. In what order do the cards come up?
2. Put 1, 2 and 3 in sorted order and play the routine. Which card comes up second?
3. In one turn, what do you need to know about a card to move it?
4. So could you play the routine on a deck with no cards placed yet? Show `turn-order` at its start, then step through it.
5. Read the blue column down at the end. What does it tell you?
6. Which card must the first of those positions hold? And the second?
7. In a plain list, what happens to the other items when you remove the first?
8. We only take from the front and add at the back. What does both cheaply? Show `deal`, then step through it.
9. Why does the largest card end up second from the top in this deck?

## Traps

- **Returning the cards sorted.** Ask which card comes up second. Let them run `three-cards`.
- **Dealing the cards in the order they were given.** The first position to come up needs the smallest card, so sort first. Let them run `four-cards`.
- **Dropping the second position instead of moving it to the back.** Ask where its card goes. Let them run `two-cards`.
- **Reading the turn order the wrong way round.** It gives a position for each turn, not a turn for each position. Small decks hide the mistake. Let them run `falling-cards`.
- **Moving a position when none is left.** Ask what the last turn does. Let them run `single-card`.

## Prerequisites

- Sorting a list of numbers.
- A queue: adding at the back and taking from the front.
