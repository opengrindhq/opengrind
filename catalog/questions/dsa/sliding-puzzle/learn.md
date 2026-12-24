## Pattern

Breadth-first search over arrangements: each board is a point, each slide is a step of cost one, and the search takes the nearest boards first.

## Key insight

Every slide costs exactly one step. So if all boards at one step are taken before any at two, and so on, the target is taken at its fewest steps. There are only 720 arrangements, so every reachable board can be remembered.

## Questions that lead there

1. Show `question`. Which tiles can slide right now, and what does each slide leave you with?
2. How would you find any way to the target, with no cleverness at all?
3. Show `dive`, then step through it. It found the target. Is its answer the one we were asked for?
4. Think of each board as a point and each slide as a line between two points. What is the question asking for now?
5. Which boards should be looked at first, if we want the first arrival to be the shortest? Where does a new board belong in the line of waiting boards?
6. Show `nearest`, then step through it. At each step, where do the new boards go, and why there?
7. The target is reached early but taken late. Could a shorter way still turn up in between?
8. How could you write a board down so that "have I seen this one?" is a single lookup?
9. How many arrangements of six values are there? What happens to the search when the target is not among the ones it can reach?

## Traps

- **Returning the first way found by going deep.** Ask: "Does the first way have to be the shortest?" On `two-slides` it gives 12, not 2. Let them run `trap-long-way` too.
- **Forgetting the boards already reached.** Any slide can be undone, so the search goes round forever. Let them run `unreachable-swap`.
- **Treating the end of the top row and the start of the bottom row as neighbours.** They are cells 2 and 3 in the text, but they don't touch. Let them run `deepest`: it gives 9, not 21.
- **Adding up how far each tile is from its place.** That is never more than the answer, but often less, because tiles block each other. On `deepest` it adds up to 5, and the answer is 21.

## Prerequisites

- Graphs as points and lines, and a queue.
- A hash map from a text to a number.
- Turning a row and a column into one cell number.
