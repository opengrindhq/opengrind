## Pattern

Count the good substrings by where they end. For each end, one sum says how many starts work. It is a form of sliding window.

## Key insight

A start works when the last `a`, the last `b` and the last `c` are all inside the substring. So the earliest of those three places is the last start that works, and every start before it works too.

## Questions that lead there

1. Show `question`. Which substrings that end at the `c` hold all three letters?
2. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings is that for 50,000 letters?
4. Look at one row. Once a cell is green, why does the row stay green?
5. Now look down one column, so the end stays put. Where are the green cells, and where do they stop?
6. For one end, which copy of each letter is the closest one behind it?
7. Of those three places, which one decides how late a start can be?
8. If that place is 3, how many starts work? What about a letter that hasn't turned up yet?
9. So what do you need to remember for each letter? Show `last-places`, then step through it.
10. At place 4 the earliest place didn't move. Why does the column still add 2?

## Traps

- **Counting one substring for each end.** Ask how many starts work for the last letter of `aabc`. Let them run `aabc`.
- **Using the latest of the three places.** Ask which letter goes missing first as the start moves right. Let them run `shortest-cab`.
- **Setting the places to 0 at the start.** Then a letter that never appeared looks as if it sits at place 0. Let them run `example-2`.

## Prerequisites

- A single pass with a running total.
- Counting the places from 0 to `p`: there are `p + 1`.
