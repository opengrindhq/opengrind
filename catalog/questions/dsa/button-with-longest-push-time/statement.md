A child presses buttons on a keyboard. You get a list of presses in the order they happened. Each press is a pair `[index, time]`, which means the button with that index was pressed at that time.

The presses are sorted by time, from earliest to latest, and no two share a time.

The time a press takes is the time since the previous press, or since time `0` for the first press. Each button may be pressed many times, and each press is measured on its own.

<figure data-figure="question"></figure>

Return the index of the button whose single press took the longest. If several presses share the longest time, return the smallest button index among them.

## Constraints

- `1 <= events.length <= 1000`
- `events[i] == [index, time]`
- `1 <= index <= 10^5`
- `1 <= time <= 10^5`
- The presses are sorted by time, from earliest to latest, and no two share a time.
