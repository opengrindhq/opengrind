## Pattern

Substring search in a repeated string: work out which starts are different, and that limits how many copies to join.

## Key insight

Every copy is the same, so only the starts inside the first copy are different. Such a start pushes b along by less than one copy. So one copy more than the fewest long-enough count gives every start room.

## Questions that lead there

1. Show `question`. Does b appear in one copy of a? In two?
2. If we keep joining copies until b appears, when do we stop if it never does?
3. Compare starting at the first letter of copy 1 with starting at the first letter of copy 2. What letters follow each?
4. So how many different starts are there? Show `starts`, then step through it.
5. Once a start works, how do you count the copies b reaches into? Why must the start be part of that sum?
6. What do you return when every start fails? Show `no-start`, then step through it. What does its last row tell you?
7. What does trying every start cost when both strings are 10,000 letters long?
8. Now use a substring search instead. What is the fewest copies that could ever hold b?
9. Show `two-counts` and take one step. Which rows had no room to finish?
10. How far past the end can a start in the first copy push b? Take the next step.
11. If both searches fail, why is no larger count worth trying? Show `neither-count`.

## Traps

- **Stopping at the fewest copies that are long enough.** Ask: "What if b starts at the last letter of the first copy?" Let them run `one-copy-trap`.
- **Trying only one and two copies.** Ask: "How many copies does b need when it is longer than two of them?" Let them run `two-copies-trap`.
- **Joining copies until b appears.** Ask what happens on `no-match-letters`, where it never does.

## Prerequisites

- Substring search: finding one string inside another.
- Rounding a division up.
- The remainder, to wrap from the end of a string back to its start.
