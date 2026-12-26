## Pattern

Read the list once, keep a tally for each value, then check each finished tally.

## Key insight

A tally is how many times a value appears. Only the final tally decides whether a value counts as odd or even. Every number belongs to one tally, so a single pass over the list gives them all.

## Questions that lead there

1. Show `question`. How many times does 7 appear? Does it matter that 7 is itself an odd number?
2. How would you get one value's tally in the simplest way? Show `scan-each`, then step through it.
3. Why does the second 7 turn its row grey?
4. How many numbers are read if all 5,000 are different?
5. Read the list only once. What must you keep, so each number adds to its own tally? Show `tally-once`, then step through it.
6. The tally of 3 is odd, then even, then odd again. When is it safe to judge it?
7. What does a purple box say about a tally? How would code find that out? Show `check-tallies`, then step through it.
8. You know how many tallies are odd. How do you get the even answer without checking again?
9. Is every value that repeats even? Show `wrong-repeat`, then step through it.

## Traps

- **Calling every repeat even.** Ask whether three is odd or even. Let them run `triple-only`.
- **Adding up the tallies.** Ask whether the answer counts values or positions in the list. Let them run `mixed-triple`.
- **Counting a value again when it comes back.** Ask how many times 8 should count in a list of two 8s. Let them run `pair-same`.
- **Returning the pair in the wrong order.** Ask which answer comes first. Let them run `example-2`.

## Prerequisites

- Reading and updating a map from a key to a number.
- Telling odd from even by the remainder after dividing by 2.
