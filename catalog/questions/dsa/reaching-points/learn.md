## Pattern

Start from the target and undo moves, because each move has exactly one possible undo. Jump over long runs of the same undo at once.

## Key insight

The larger coordinate was the last one changed. Undoing a run of such moves is the same as a remainder, so the walk back takes a logarithmic number of jumps. When one coordinate reaches its start, the other must sit a whole number of steps above its own start.

## Questions that lead there

1. From the start, what does one move look like? Is it easier to read the moves forwards or backwards?
2. Given the target, how many earlier points could have produced it?
3. If the target has a larger x than y, which coordinate was the last one changed, and what was the value before?
4. When the smaller coordinate is repeated many times, what does the larger coordinate become?
5. Once one coordinate matches its start, what must be true about the other?

## Traps

- **Trusting a matching coordinate.** Ask: "Does the other coordinate have to land exactly on its start?" Let them run `gap-not-multiple`.
- **Wrapping past the start.** A full remainder can jump below a start coordinate that the walk back should have stopped at. Let them run `stop-before-wrapping`.

## Prerequisites

- Greatest common divisor, and why repeated subtraction behaves like a remainder.
- Reading a loop as a process with a clear stopping condition.
