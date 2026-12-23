## Pattern

Backtracking with a budget: count exactly how many must go first, then search only the ways to remove that many.

## Key insight

One read from the left tells how many `)` and how many `(` must go, but not which ones. The search then needs two rules. Remove a parenthesis only while one of its kind is still left to remove. Keep a `)` only when a `(` is open for it.

## Questions that lead there

1. Show `question`. Why are there two answers here? Why isn't `ab` one of them?
2. How would you find every answer with no cleverness? How many ways are there with 20 parentheses?
3. How do you check that one string is valid by reading it once? Show `every-choice`, then step through it.
4. Many choices were skipped or failed. Could we know how many to remove before trying any?
5. Read `())(` from the left. Which character first proves that something must go? Show `count`, then step through it.
6. Must it be that `)` that goes, or could it be an earlier one?
7. What do the two counts at the end say about every answer?
8. Now go through the string deciding on each parenthesis. When may you remove one? When may you keep a `)`? Show `search`, then step through it.
9. Pick a crossed-out circle. Which rule refused it?
10. Two paths end in the same string. What should happen to the second one?

## Traps

- **Only one answer.** Ask whether the first removal that works is the only one. Let them run `two-choices-of-open`.
- **The same answer twice.** Removing either of two neighbouring `)` leaves the same string. Ask what the list should hold. Let them run `pair-and-stray`.
- **Keeping a `)` with nothing open.** The totals can still look right at the end. Ask what a reader coming from the left sees at that `)`. Let them run `one-of-each-kind`.
- **Forgetting the end check.** A `(` can always be kept, so a path can end with one open. Ask what must be zero at the end. Let them run `example-2`.

## Prerequisites

- Checking parentheses with a running count.
- Recursion that makes a choice and takes it back.
- Sets, for keeping each answer once.
