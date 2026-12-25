## Pattern

A sorted list where a count can be read off the position where one group of values ends.

## Key insight

In a sorted list the negatives come first, then any zeros, then the positives. So two boundaries give both counts. The position of the first value that is zero or more is the number of negatives. The length minus the position of the first value above zero is the number of positives. Each boundary is found by halving, without reading every value.

## Questions that lead there

1. Show `question`. Which values count, and which count for neither side?
2. What is the simplest way to get both counts? Show `scan`, then step through it.
3. Could we stop reading at the first zero? Show `stop-at-zero`, then step through it.
4. Would counting in one pass change if the list were in no order? What were we told that it never uses?
5. Where do the negatives sit in a sorted list? Where do the zeros and the positives sit?
6. If the first value that is zero or more is at position 2, how many negatives are there?
7. Which position tells you how many positives there are, and how? Now show `boundaries`, then step through it.
8. You look at the middle value and it is zero or more. What do you know about everything after it?
9. What do you know if the middle value is negative? Show `halve`, then step through it.
10. What does the first search return when every value is negative?

## Traps

- **Counting zeros as positive.** They use one boundary for both counts. Ask whether zero is above zero. Let them run `zero-padded`.
- **Stopping at the first zero.** Ask what comes after the zeros in a sorted list. Let them run `zero-padded`.
- **Missing a boundary past the end.** They end the search range at the last position. Ask where the first value that is zero or more is when there is none. Let them run `all-negative-equal`.

## Prerequisites

- Lists and positions that start at 0.
- What sorting says about the values before and after a position.
- Counting in one pass over a list.
