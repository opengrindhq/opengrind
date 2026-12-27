## Pattern

Sort by start, then one walk that keeps the latest end seen so far.

## Key insight

The cursor is the earliest start not ruled out yet. In order of start, a gap before the next meeting that is too short rules out every start up to that meeting's end. A gap that is long enough is safe to take: earlier meetings are over by the cursor, and later ones start after the gap.

## Questions that lead there

1. Show `question`. Where would you put the new meeting, and how did you find the place?
2. Suppose a new meeting fits somewhere. Slide it earlier. What can stop it?
3. So which starts are worth trying? Show `try-starts`, then step through it.
4. How many checks could that take for 100,000 meetings?
5. Each try reads the whole list again. In what order could we take the meetings, so that the ones ahead can't reach back into a gap?
6. Show `walk` at its start. What does the cursor stand for?
7. Step through `walk`. Before each step, ask: how long is the gap, and which starts does this meeting rule out?
8. At the meeting from 120 to 180, ask why the cursor doesn't move.
9. The walk has passed every meeting and found nothing. Is there any free time left to check? Show `no-room`, then step through it.
10. What if the cursor just took each meeting's own end? Show `forgets`, then step through it.

## Traps

- **Copying each meeting's own end.** A short meeting inside a long one pulls the cursor back into busy time. Let them run `nested-trap`.
- **Forgetting the time after the last meeting.** Returning -1 as soon as the loop ends misses it. Let them run `last-minute-free`.
- **Forgetting the end of the day.** Returning the cursor after the loop without a check lets the new meeting run past midnight. Let them run `no-room-after-last`.
- **Asking for more than the exact length.** With `>` in place of `>=`, a gap that fits exactly is passed over. Let them run `one-minute-gap`.
- **Skipping the sort.** The gap before the first meeting in the list may hold a meeting listed later. Let them run `unsorted-gap`.
- **Starting the cursor at the first meeting's end.** The free time before the first meeting is lost. Let them run `late-start-day`.

## Prerequisites

- Sorting a list of pairs by their first value.
- Telling when two stretches of time overlap.
- Keeping the largest value seen so far in a loop.
