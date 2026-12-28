## Pattern

A sliding window with a map of counts. It takes in one letter on the right each time, drops letters on the left only while it holds too many different ones, and is measured only when it holds exactly k.

## Key insight

Once a start has too many different letters, reading further never fixes it, so the left edge only moves forward. The window left after shrinking is the longest that could count for its end. If even that one has too few different letters, nothing that ends there counts.

## Questions that lead there

1. Put up question. What makes a run of letters count, and what is asked for?
2. Take one start and read letter by letter. When does the run begin to count, and when does it stop for good?
3. Put up starts and step through it. Why does every row go grey, then blue, then red, and never back?
4. In that picture, which letters are read again and again?
5. When a new letter makes too many different ones, which end of the run can fix it?
6. What must you keep about the letters in the run to know when one of them is really gone?
7. Put up window and step once. The window holds too few. Could another start with the same end do better?
8. Step to the end. When the last a joins, why must left pass both copies of b?
9. Put up unchecked and step through it. Which line is missing, and for which strings does it matter?
10. How far can each edge travel across the string? What does that say about the total work?

## Traps

- **Measuring a window with too few different letters.** Ask: "What should come back when the whole string has fewer than k?" Let them run `unary-trap`.
- **Starting over at the letter that breaks the window.** Ask: "Could the best run begin inside the old window?" Let them run `best-inside`.
- **Zero counts left in the map.** Ask: "After the last copy of a letter leaves, is that letter still in the window?" Let them run `example-1`.
- **Shrinking at exactly k.** Ask: "Is a window with exactly k different letters too big?" Let them run `example-2`.

## Prerequisites

- Strings indexed by position.
- Hash maps for counting.
