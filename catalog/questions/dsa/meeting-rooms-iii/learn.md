## Pattern

A simulation in sorted order, with two heaps: the free rooms by number, and the busy rooms by finish time.

## Key insight

Place the meetings in the order they asked. Everyone ahead already has a room, so a waiting meeting is simply the next one to place. It takes the room that finishes first and keeps its length, so its finish time is that room's finish time plus its length.

## Questions that lead there

1. Show `question`. Which room does each meeting get while some room is free?
2. The third meeting asks for a time when both rooms are busy. When does it begin, and when does it end?
3. If two meetings are waiting, which goes first? So in what order can we place them all?
4. Show `timetable`, then step through it. Before placing a meeting, which rooms must be freed?
5. At the third step both rooms are free. Which one does the rule give, and does it matter which was freed first? Step through `freed-first` to see a queue of free rooms go wrong.
6. At a crossed column, every room is busy. Which room does the meeting get, and what is its new finish time? Step through `old-end` to see what happens if it keeps the old one.
7. Two meetings wait for the same room. Why does the later one never jump ahead?
8. Which two questions do we ask about the rooms for every meeting? What answers each one quickly?
9. How do we read the answer from the counts, and which room wins a tie?

## Traps

- **Keeping the old end time.** Ask: "This meeting began late. When is it really over?" Let them run `no-shift-trap`.
- **Taking the room freed first.** Ask: "Two rooms are free. Does the rule care which was freed first?" Let them run `fifo-trap`.
- **Treating a room that ends at the start as busy.** Ask: "One meeting ends at 3 and the next starts at 3. Is the room free?" Let them run `ends-at-start`.
- **Breaking a tie the wrong way.** Ask: "Two rooms hosted the same number. Which one do we return?" Let them run `tie-trap`.

## Prerequisites

- Sorting pairs by their first value.
- A min-heap: adding an item, and removing the smallest.
