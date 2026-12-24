## Pattern

Keep the overlaps of the accepted intervals in a list of their own, and check each new interval against that list.

## Key insight

A triple booking needs a moment that two bookings already cover. So a new event is safe unless it overlaps a stretch covered twice. When an event is accepted, its overlaps with the earlier bookings become new stretches covered twice.

## Questions that lead there

1. Show `question`. How many events can share one moment before the calendar must refuse? Which of the four can be added?
2. Time runs up to a billion. At which moments can the number of open events change?
3. How would you write `book` from that alone? Show `count-open`, then step through it.
4. What if one event ends just as another starts? Which should the count take first?
5. Each call counts the whole calendar again. What would you like to know already when a new event arrives?
6. Where, exactly, can a triple booking happen?
7. Show `covered-twice`, then step through it. The third event overlaps two bookings. Why is it accepted?
8. Look at the fourth event. Which two bookings already cover the time it runs into?
9. You accept an event. Which stretches are newly covered twice, and how do you work out where each begins and ends?
10. Show `check-then-record`, then step through it. Why must the check come before any recording?
11. How many stretches can the list hold after `n` bookings? What does one call cost?

## Traps

- **Refusing events that only touch.** Ask whether the moment an event ends is part of it. Let them run `touch-double-end`.
- **Refusing any event that overlaps two bookings.** Ask how many events must share one moment for a triple booking. Let them run `two-separate-bookings`.
- **Recording before the check.** Ask whether a refused event may leave any mark on the calendar. Let them run `refused-leaves-no-trace`.
- **Forgetting to record the overlaps.** Ask what happens to the time the new event shares with an earlier booking. Let them run `triple-nested`.
- **Recording an overlap that isn't there.** Ask what the later start and the earlier end look like when two events never meet. If the code keeps that pair, let them run `adjacent-tiny`.
- **Counting a start before an end at the same moment.** In the version that counts open events, ask which one the sort puts first. Let them run `touch-double-end`.

## Prerequisites

- Intervals that leave out their end, and the test for when two of them overlap.
- The overlap of two intervals: the later start and the earlier end.
- A class that keeps its data between calls.
