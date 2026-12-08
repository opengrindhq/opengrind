## Pattern

Keep a short list of what is already fully booked twice, and check each new event against it.

## Key insight

A triple booking needs a moment that is already covered twice. So a new event is safe unless it overlaps a stretch that has two bookings. When an event is accepted, the parts where it meets earlier bookings become new double-covered stretches.

## Questions that lead there

1. How many events can share one moment before the calendar must refuse?
2. If a new event overlaps only single bookings, can it ever cause a triple booking?
3. Where can a triple booking happen, exactly?
4. What do you need to store, so a new event can be checked without rereading every booking?
5. When you accept an event, which new stretches become double-covered?
6. Does an event that starts where another ends overlap it?

## Traps

- **Refusing touching events.** Ask whether the moment an event ends is part of it. Let them run `touch-double-end`.
- **Refusing any two overlaps.** Ask how many events must share one moment for a triple booking. Let them run `two-separate-bookings`.
- **Changing the state of a refused event.** Ask whether a refused event may leave any mark on the calendar. Let them run `refused-leaves-no-trace`.
- **Forgetting the new double stretches.** Ask what happens to the overlap of the new event with an earlier booking. Let them run `triple-nested`.

## Prerequisites

- Half-open intervals, and how two of them overlap.
- Lists of stretches, and updating them after each accepted event.
- Thinking about the cost per call when the number of calls is limited.
