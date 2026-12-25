## Pattern

Simulation with a hash set: turn each step into a position, and remember every position seen.

## Key insight

A crossing is a repeated square, not a pattern in the letters. Each new square needs one answer: have I been here before? A set gives it in one lookup, however long the walk is.

## Questions that lead there

1. Show `question`. After the first two letters, which square is the walker on?
2. How many numbers name a square? What does each letter do to them?
3. Which square has the walker visited before reading any letter?
4. After a step, what would you compare the new square with? Show `scan`, then step through it.
5. Look at the rows of the triangle. What happens to them as the walk gets longer? How many comparisons is that for 10,000 steps with no crossing?
6. Does a step need to know when the walker was on the square, or only whether?
7. What could answer that without going through every square? Show `lookup`, then step through it.
8. In each step, why do we ask before we add?
9. Can a walk hold both an N and an S and never cross? Show `no-crossing`, then step through it.

## Traps

- **Forgetting the origin.** Ask which square the walker stands on before the first step. Let them run `two-steps-back`.
- **Adding the square before asking for it.** Ask what the lookup then finds on the very first step. Let them run `straight-east`.
- **Looking only for a step that undoes the one before.** Ask how a loop closes. Let them run `square-loop`.
- **Looking only at which letters appear.** Ask which column the walker is in when it goes south. Let them run `north-then-south-away`.
- **Checking only where the walk ends.** Ask whether the walker could cross an old square and walk on. Let them run `back-in-the-middle`.

## Prerequisites

- Coordinates on a grid, and what one step does to them.
- A set: adding a value, and asking whether a value is in it.
