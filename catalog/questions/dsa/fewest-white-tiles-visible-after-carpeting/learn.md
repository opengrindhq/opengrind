## Pattern

Dynamic programming over a prefix and a budget: the first `i` tiles, and how many carpets they may use.

## Key insight

The last tile is either bare or the end of a carpet. Either way, what is left is a shorter floor with the same question. Its answer depends only on its length and the carpets left, so it is worked out once and read again.

## Questions that lead there

1. Show `question`. Where would you put the two carpets? How many white tiles still show?
2. What happens if each carpet starts on the first white tile still showing?
3. Look only at the last tile. What are the two things that can happen to it?
4. If a carpet lies on the last tile, where must that carpet end? Which tiles are left to settle?
5. When can you stop without trying anything more?
6. Show `both-choices`, then step through it. Which question comes up twice? Does it matter where the other carpet went?
7. So what is worth writing down, and what would one box hold?
8. With no carpets at all, what does each box say?
9. Show `carpet-by-carpet`, then step through it. For each box, what does blue mean, and what does orange mean?
10. What does the code read when a carpet is longer than the tiles so far? Why is that allowed?

## Traps

- **Starting each carpet on the first white tile.** Ask whether that white tile has to be covered at all. Let them run `greedy-trap`.
- **Always covering the fullest stretch first.** Ask what that carpet leaves on each side of it. Let them run `fullest-spot-trap`.
- **Overwriting one row in place.** Ask: "How many carpets has this box already used?" Let them run `one-carpet-two-whites`.
- **Refusing a carpet that sticks out past the first tile.** Ask whether it could slide right and overlap. Let them run `carpets-must-overlap`.
- **Reading one column too close.** Ask which tiles the carpet covers, and which box comes just before them. Let them run `one-tile-carpet`.

## Prerequisites

- Running counts along a list, also called prefix sums.
- Recursion that tries every choice.
- Filling a row of answers from the row before it.
