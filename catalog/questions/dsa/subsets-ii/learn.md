## Pattern

Backtracking over a sorted list: build a subset one value at a time, and in each place try each different value once.

## Key insight

Two equal values make a repeat only when they are tried in the same place. After sorting they are neighbours, so skip a value equal to the one before it, unless it is the first one tried there.

## Questions that lead there

1. Show `question`. The list holds two 4s. Why is `[4]` returned only once?
2. How would you list every subset if you didn't mind repeats? Show `all-choices`, then step through it.
3. Which boxes are crossed out? What did each one pick differently from the tinted box?
4. For ten equal values, how many subsets does this build, and how many does it keep?
5. How could you know a subset will be a repeat before building it? What does sorting the list do for you?
6. Show `cut-repeats`, and step to the first crossed-out box. What was tried in that place just before?
7. Could the skipped 4 have started anything the first 4 didn't?
8. One step earlier, the second 4 was taken, though it equals the 4 before it. What was different there?
9. What if the code skipped every value equal to the one before it? Show `cut-too-much`, then step through it.

## Traps

- **Skipping every repeat.** Ask where the first copy is now: tried in this same place, or already in the subset? Let them run `pair-then-larger`.
- **Not sorting first.** The skip only sees neighbours. Ask which equal values stand side by side, then let them run `gapped-repeats`.
- **Thinking only pairs matter.** Ask what each place tries when every value is the same. Let them run `all-equal`.
- **Recording the path itself.** Every subset in the answer then changes as the path does. Ask what is in the answer after the last value is taken back out. Let them run `example-1`.

## Prerequisites

- Recursion that adds a value, calls itself, then takes the value back out.
- Sorting puts equal values side by side.
- Every subset of a list as a take-or-leave choice for each value.
