## Pattern

String matching with a prefix table (the prefix function of KMP). Here it finds how much of one string the other one ends with, in one pass. It is run twice, once for each order.

## Key insight

The letters just matched are the front of the string being laid down. So that string alone says which of its shorter fronts also end there. Keep the longest one after a mismatch. When the letters run out, what is still matched is the longest overlap.

## Questions that lead there

1. Show `question`. Which letters are shared at the end of `str1` and the front of `str2`? Is anything shared the other way round?
2. What do we return when the two overlaps are equally long?
3. How would you find one overlap with no cleverness at all? Why go from the longest length down? Show `every-length`, then step through it.
4. Two strings have 100,000 letters, almost all the same letter. How many comparisons could that take?
5. Back in `every-length`, look at start 0 in the first grid. Three letters agree and the next one differs. Which of those three could begin a later row?
6. Did you need the top string to answer that? What could we work out from the other string alone?
7. Show `fallback`, then step through it. At letter 5 the front can't grow. Which shorter front do we try, and where is it written?
8. Show `slide`, then step through it. At letter 3 in the second grid, how many letters are kept? Why is it safe to skip the row between?
9. At letter 5 all of `abaa` agrees. Why is that not the overlap yet? What must happen before the next letter?
10. When the letters run out, why is the row we are on the longest overlap?
11. How many times is each letter of the top string visited? What does that make the cost for both orders?

## Traps

- **Sending a tie the wrong way.** Ask: "Both overlaps are 1. Which string goes first?" Let them run `tie-swap`.
- **No fall back after a full match.** Ask what comes after the last letter of the string being laid down. Let them run `contained`. Python and Java stop with an error there; C++ and JavaScript still pass, by accident.
- **Starting from nothing after a full match.** Ask which letters of the match could begin a later row. Let them run `example-4`.
- **Trying lengths from the shortest up.** Ask whether the first length that fits is the longest. Let them run `second-overlap-wins`.
- **Mixing up the two directions.** Ask whose end and whose front each call compares. Let them run `example-1`.

## Prerequisites

- Prefixes and suffixes of a string.
- Comparing two strings letter by letter.
- Reading a value from an array that the same loop is filling.
