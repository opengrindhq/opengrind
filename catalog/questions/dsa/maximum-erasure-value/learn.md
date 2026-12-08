## Pattern

A run that can grow at one end and shrink at the other, while keeping a property that must stay true.

## Key insight

A run without repeats only ever changes at its two ends. Adding a value at the back is safe. A repeated value forces the front to move forward until the repeat is gone. Each position enters and leaves once, so the work is linear.

## Questions that lead there

1. Write the simplest method you can think of. For a run that is 10,000 values long, how many times is each value looked at?
2. When a run stops at a repeat, which values before the repeat could still be part of a good run?
3. What happens to the start when the repeated value was seen before the start of the run?
4. What must be true of the run at every moment, and what changes when a value joins or leaves it?
5. Does the longest run always have the biggest sum? Try a small example with a big value.

## Traps

- **Moving the start backwards.** Ask: "Can the start ever go back?" Let them run `old-gap`.
- **Picking the longest run.** Ask whether length and sum always agree. Let them run `longest-beats-heaviest`.

## Prerequisites

- Arrays and a single pass over them.
- Sets and checking membership in constant time.
