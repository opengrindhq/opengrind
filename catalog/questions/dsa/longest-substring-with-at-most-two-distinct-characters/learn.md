## Pattern

A sliding window with a count of each letter in it. It takes in one letter on the right each time, and drops letters on the left only while it holds three different ones.

## Key insight

When a third letter breaks a stretch, there is no need to start again. Drop letters from the left only until two different ones remain. An earlier start can never work again, so the left end only moves forward.

## Questions that lead there

1. Put up question. What makes a stretch allowed, and what do we return?
2. How would you find the answer by trying every start? Put up every-start and step through it. What does each row of the grid hold?
3. Look at the crossed-out cells. Once a third letter turns up, why does every longer stretch from that start fail too?
4. Compare two rows next to each other. Which letters does the second start read again?
5. When a third letter joins, which end of the stretch can fix it? How many letters must go?
6. Put up make-room and step through it. Why isn't dropping one a enough? What has to happen to a count before you can stop?
7. Put up window and step through it. Why is every stretch in a column settled by one step?
8. Put up restart and step to the first letters it throws away. Which of them was still useful?
9. How far can each end of the window travel? What does that say about the total work?

## Traps

- **Starting again at the third letter.** Ask: "Could the best stretch begin before that letter?" Put up restart, then let them run `restart-trap`.
- **Forgetting a letter while a copy is still inside.** A set of letters does this. Ask: "One c has left. Is there still a c in the window?" Let them run `example-2`.
- **Leaving a zero in the counts.** The entry still counts as a letter, so the window drops too much. Ask: "Its last copy has gone. Does the letter still count?" Let them run `mississippi`.
- **Ignoring case.** Ask: "Are capital A and small a the same letter here?" Let them run `mixed-case`.

## Prerequisites

- Strings indexed by position.
- Hash maps for counting.
