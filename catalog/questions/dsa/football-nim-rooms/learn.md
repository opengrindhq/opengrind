## Pattern

A game where the players can't affect each other. Work out how long each one can last, then compare.

## Key insight

One football a turn is the slowest way to play, so a room lasts as many turns as it has footballs. The first player wins from the larger room, and no choice of room wins when they are equal.

## Questions that lead there

1. Show `question`. Can a move in room one change anything in room two?
2. So what is a player really trying to do in their own room?
3. A basket holds 2 footballs. How many turns can you get out of it, and how?
4. How would you find the winner by acting the round out? Show `play`, then step through it.
5. How long could that take when a room has 100,000 baskets of a billion footballs?
6. How many turns is one basket worth? Could you add them without playing? Show `count-turns`, then step through it.
7. The first player has the larger room. Is there anything the second player can do about it?
8. What if both rooms last equally long? Ask who gets stuck first, then show `equal-rooms`.

## Traps

- **Using Nim's XOR rule.** Ask whether the two players ever take from the same basket. Let them run `xor-trap`.
- **Calling equal rooms a win.** Ask who has to make the next move when both rooms are empty. Let them run `example-3`.
- **Checking only room one for the first player.** Ask who chooses the rooms. Let them run `one-against-two`.
- **Adding in 32 bits.** In C++ or Java, ask how large a room's total can get. Let them run `overflow-sums`.

## Prerequisites

- Adding up an array in one pass.
- Knowing when a sum needs a 64-bit integer.
