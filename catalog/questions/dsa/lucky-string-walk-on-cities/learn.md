## Pattern

Dynamic programming over positions in a walk: one best count for each pair of city and block, filled a block at a time.

## Key insight

The letters still to come depend only on where the walk stands now. So for each city and block, only the smallest count so far matters. It comes from the smallest count among the city's neighbours one block earlier, plus the city's own wrong letters.

## Questions that lead there

1. Show `question`. Which cities could stand on the first block, and how many letters does each get wrong?
2. Why not go to the best next city each time? Let them run `greedy-trap`.
3. How would you find the answer with no cleverness? Show `every-walk`, then step through the first four walks.
4. Step to the fifth walk. Where does it stand at the middle block, and which earlier walk stood there too?
5. Can the fifth walk ever end with fewer mismatches than the best that the first could reach? Why not?
6. So how many walks must you remember for each city and block?
7. How many numbers is that, for 50 cities and 500 blocks?
8. Show `one-box-per-city` at its start. What goes in the first row? Then step through it.
9. Where in the last row is the answer?
10. City 3 spells the last block exactly. Why is its box crossed out?
11. How many rows does the code need to keep?

## Traps

- **Going to the best next city each time.** A slightly worse start can lead to a perfect match. Let them run `greedy-trap`.
- **Taking the smallest count of the whole row above.** It may belong to a city with no road to this one. Let them run `disconnected-pair`.
- **Letting the walk stay in the same city.** Every move must use a road. Let them run `disconnected-pair`.
- **Counting the best of no neighbours as 0.** A city with no roads then looks free. Let them run `disconnected-pair`.
- **Writing the new counts over the old ones.** Later cities then read this block's counts, not the last block's. Let them run `five-ring`.

## Prerequisites

- A graph kept as a list of neighbours for each city.
- Trying every choice with recursion.
- Counting the positions where two strings differ.
