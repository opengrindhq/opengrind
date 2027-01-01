## Pattern

Frequency counting: count how often each value appears, then decide from the largest count.

## Key insight

The suits matter only if all five match. After that, the size of the largest group of cards with one rank names the hand.

## Questions that lead there

1. Show `question`. Which of the four hands looks at suits, and which look at ranks?
2. Which hand should we check first, and what would prove it? Show `one-suit`, then step through it.
3. Suppose there are two different suits. What do we need to know about the ranks now?
4. How would you find the largest group by reading the cards again and again? Show `compare-every-card`, then step through it.
5. Which of those steps told us nothing new, and why?
6. What could we keep so that each card is read only once? Show `count-ranks`, then step through it.
7. At the end, which single number names the hand? Which hand do you compare it with first?
8. Is a hand with three different ranks always Three of a Kind? Show `two-small-groups`, then step through it.
9. What should happen when four cards share a rank?

## Traps

- **Asking for exactly three.** Four cards of one rank are still Three of a Kind. Let them run `four-of-a-kind`.
- **Counting the different ranks.** Three different ranks can be two pairs. Let them run `two-pairs`.
- **Looking for a pair first.** A hand can hold three of one rank and two of another. Let them run `full-house`.
- **Leaving out the suits.** Five different ranks can still be a Flush. Let them run `example-2`.

## Prerequisites

- Reading a list once with a loop.
- Storing a number for each key and updating it.
