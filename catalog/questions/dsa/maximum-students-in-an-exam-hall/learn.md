## Pattern

Bitmask DP over rows: one number stands for how a row is filled, and one best total is kept for each number.

## Key insight

A row only limits the row right behind it. So of all the plans that end in the same row pattern, only the one with the most students matters.

## Questions that lead there

1. Show `question`. One student sits down. Which seats must now stay empty, and which nearby seat may still be taken?
2. How would you fill the front row, looking at that row only? Show `leftmost-first`, then step through it.
3. The middle and right seats both held one student. When did we learn which was better?
4. So what should we keep after the front row, instead of one choice?
5. How many ways can three seats be filled? How many are left when nobody sits side by side? Show `row-patterns`, then step through it.
6. What does moving everyone one seat to the left tell you?
7. Two plans end in the same pattern, one with 5 students and one with 4. Can the plan with 4 ever win from here?
8. The back row fills its left and right seats. Which seats in front must be empty? How do you get them from the pattern with two shifts?
9. Which totals from the front row may you build on, and which of them do you take? Show `row-by-row`, then step through it.
10. Where is the answer when the last row is done?

## Traps

- **Locking in one choice for each row.** The fullest row, leftmost on a tie, can block the row behind. Ask: "What does this choice cost the next row?" Let them run `greedy-trap`: it gives 1, and the answer is 2.
- **Forgetting neighbours in the same row.** The check between rows doesn't cover them. Let them run `two-good-in-a-row`: without the side-by-side check it gives 2, and the answer is 1.
- **Ruling out the seat straight in front.** Only the diagonal seats matter. Let them run `good-column`: with the extra rule it gives 2, and the answer is 4.
- **Dropping the empty pattern.** A row may have no good seat at all. Let them run `column-with-gap`: after the broken row there is no total left, so the rows behind have nothing to build on.

## Prerequisites

- Reading and setting single bits: and, or, and shifts.
- Dynamic programming on a table where each row is worked out from the row before.
