## Pattern

Count what every part must share, use it to find where each part's number starts, then compare digits once.

## Key insight

Equal binary numbers have the same number of ones, so we know which ones each part gets. The last part must run to the end of the list, so its digits are known too. The other two parts must read those same digits from their own first ones.

## Questions that lead there

1. Show `question`. If a part has zeros in front, what do they do to the number it reads?
2. How would you solve it with no cleverness at all? Show `every-cut`, then step through it.
3. How many pairs of cuts is that for 30,000 digits, and what does each one cost?
4. Two binary numbers are equal. What can you say about how many ones they have?
5. So the list has six ones. Which of them must be in the first part? Show `anchors`, and step to the three colours.
6. Which part has no choice about where it ends? Step `anchors` to the end. What does that part read?
7. What must the other two parts look like, starting from their first ones? Show `match`, then step through it.
8. There are spare zeros after the first copy. What happens if the first part keeps one? Show `cut-places`, then step through it.
9. Can the ones share out evenly and still no cut work? Show `no-fit`, then step through it.
10. What should happen when the list has no ones?

## Traps

- **Stopping at the count.** The ones divide by three, so they return a cut without comparing digits. Let them run `counts-match-values-differ`.
- **Forgetting the zeros at the end.** They compare each part only from its first 1 to its last 1. Ask what the last part reads. Let them run `long-zero-tail`.
- **Giving the spare zeros to the wrong part.** They end the first part just before the second part's first 1. Ask what a zero at the end does to a number. Let them run `uneven-parts`.
- **Wanting parts of the same length.** They cut the list into thirds. Let them run `uneven-parts` and read each part of the answer.
- **No ones at all.** There is no first 1 to look up, or they return no cut. Let them run `three-zeros`.

## Prerequisites

- Reading a binary number, and why a zero at the end doubles it.
- Arrays, and comparing two stretches of one digit by digit.
