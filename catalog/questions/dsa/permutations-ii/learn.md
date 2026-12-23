## Pattern

Backtracking over a sorted list: fill one place at a time, and in each place try each different value once.

## Key insight

Two equal values make a repeat only when they are tried in the same place. After sorting they are neighbours, so skip a value when it equals the one before it and that one is free. Free means it already had its turn in this place.

## Questions that lead there

1. Show `question`. The list holds two 2s. Why are there only three arrangements to return, not six?
2. How would you find them all if you didn't mind building repeats? Show `every-order`, then step through it.
3. Which boxes are crossed out? What did each one do differently from the tinted box?
4. For eight equal values, how many orderings does this build, and how many does it keep?
5. How could you know a whole branch will repeat before you build it? What does sorting the list do for you?
6. Show `skip-repeats`, and step until the second 2 is taken. It equals the value before it. Why is it not a repeat?
7. Step to the first crossed-out branch. Where is the first 2 now, and what does that tell you?
8. So which one flag separates the two cases?
9. What if the code skipped every value equal to the one before it? Show `skip-too-much`, then step through it.

## Traps

- **Keeping every ordering.** Ask what changes when two equal values swap places. Let them run `trap-duplicate-branches`.
- **Skipping every repeat.** Ask where the first copy is now: put back, or in an earlier place? Let them run `trap-skip-without-used`.
- **Not sorting first.** The check only sees neighbours. Ask which equal values stand side by side, then let them run `zero-mixed`.
- **Saving the live list.** Every arrangement in the answer then changes as the list does. Ask what is in the answer once every value is put back. Let them run `example-1`.

## Prerequisites

- Recursion that adds a value, calls itself, then takes the value back out.
- Every ordering of a list of different values, built one place at a time.
- Sorting puts equal values side by side.
