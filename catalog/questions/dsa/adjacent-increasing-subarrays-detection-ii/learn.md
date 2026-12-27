## Pattern

Two passes that measure a run on each side of every position, then one pass that tries every cut. The standard name for these lengths is run lengths.

## Key insight

Two side-by-side blocks always meet at a cut. At one cut, the left block fits inside the run that ends there, and the right block fits inside the run that starts there. So the largest `k` there is the smaller of the two lengths.

## Questions that lead there

1. Show `question`. Why does this pair count, even though the list falls from 5 to 2? Can you find a longer pair?
2. How would you answer with no cleverness at all? Show `every-start`, then step through it.
3. From position 0, `k` = 2 fails and `k` = 3 works. What does that say about stopping at the first failure?
4. Look at starts 0, 1 and 2 again. What do their pairs have in common?
5. How many places can two blocks meet in a list of `n` numbers?
6. Hold one cut still. What stops the left block from growing? What stops the right one?
7. You know how long the run ending at one number is. What can the next number do to it? Show `left-lengths`, then step through it.
8. Which way would you walk to measure the run that starts at each number? Show `right-lengths`, then step through it.
9. At one cut, the left block can have at most 5 numbers and the right block at most 2. What is `k`, and why?
10. Show `cut-between-runs`, then step through it. Before each step, ask which side will decide.
11. Can both blocks sit inside one run? Show `cut-long-run`, then step through it. Where is the best cut?
12. What if two neighbours are equal? Show `equal-let-through`, then step through it.

## Traps

- **Returning the longest run.** Two blocks have to share it. Let them run `example-2`.
- **Pairing whole runs only.** Ask what a list with one long run allows. Let them run `plain-rising`.
- **Letting equal numbers through.** Ask whether 4, 4 rises. Let them run `repeated-values`.
- **Wanting a rise at the cut.** Each block only has to rise on its own. Let them run `example-1`.
- **Reading both lengths at the same position.** Then one number is counted in both blocks. Let them run `example-1`.

## Prerequisites

- Reading a list with an index and comparing neighbours.
- Filling a second list in one pass, each entry from the one beside it.
