## Pattern

A simulation with two pools: rooms that are free now, and rooms that are busy until a known time.

## Key insight

Handle the meetings in the order they were asked for, by original start. A waiting meeting is then simply the next one to go, and it takes the room that finishes first. It keeps its length, so its new finish time is that room's finish time plus its length.

## Questions that lead there

1. If there were always a free room, which room would each meeting get? Does the order you handle them in change the answer?
2. Sort the meetings by start. What do you need to know at each start time?
3. A room is done once its meeting ends. How do you find which rooms are done by a given start?
4. What happens when no room is free? Which room should the waiting meeting get, and when does it begin?
5. How long does the waiting meeting hold that room?
6. How many meetings does each room host? Which room wins a tie?

## Traps

- **Reusing the room that freed first.** Ask: "The rule names which free room. Does the order rooms were released in decide it?" Let them run `fifo-trap`.
- **Keeping the old end time.** Ask: "A waiting meeting still lasts as long as it did. Which end time did you store for it?" Let them run `no-shift-trap`.
- **Treating a room that ends exactly at a start as busy.** Ask: "The meeting ends at 3 and the next one starts at 3. Is the room free?" Let them run `ends-at-start`.
- **Breaking ties the wrong way.** Ask: "Two rooms hold the same number of meetings. Which room does the statement return?" Let them run `tie-trap`.

## Prerequisites

- Sorting pairs and sweeping through them in order.
- Using a priority queue to get the smallest value quickly.
