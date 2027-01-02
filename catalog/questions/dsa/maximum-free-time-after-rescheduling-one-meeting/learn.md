## Pattern

Prefix and suffix maximums, over the free gaps and not over the meetings.

## Key insight

Moving one meeting always joins the two gaps beside it. Its own length becomes free too, but only if it fits in a gap that doesn't touch it. The longest gap on each side of those two, carried along in two passes, settles that in one comparison.

## Questions that lead there

1. Show `question`. Where is the free time in this event, and how many separate gaps is it in?
2. Slide one meeting until it touches its neighbour. What happens to the two gaps beside it?
3. Now lift the meeting out and put it in some other gap. How much more is free than after the slide?
4. What must be true of that other gap? Could it be one of the two beside the meeting?
5. Show `move-each`, then step through it. At each step, ask whether the meeting can leave before moving on.
6. How much reading does that cost for 100,000 meetings? Which one number did each step need?
7. If the gaps were sorted by length, how far would you have to read? Show `by-length`, then step through it.
8. Which gaps lie to the right of meeting C, leaving out the one that touches it? And of meeting B? What changed?
9. Show `from-the-right`, then step through it. Ask for each number first.
10. Show `both-sides`, then step through it. When should the number for the left side change, before or after the meeting is measured?

## Traps

- **Every meeting can leave.** Ask whether there is always a gap long enough. Let them run `long-first-meeting-stuck`.
- **A gap beside the meeting counts as room.** Ask what moving into the next-door gap really does. Let them run `longest-gap-touches-it`.
- **A meeting that can't leave is skipped.** Ask what sliding it still gives. Let them run `too-long-to-jump`.
- **The left number changes too early.** If the gap just before a meeting goes in before that meeting is measured, the meeting seems to fit there. Let them run `gap-before-is-not-room`.
- **The gap after the last meeting is missing.** Ask where the free time ends when the last meeting ends early. Let them run `one-long-break`.

## Prerequisites

- Lists, and positions counted from zero.
- Keeping the largest value seen so far in a loop.
