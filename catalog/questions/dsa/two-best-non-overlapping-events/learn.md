## Pattern

Pair each item with the best compatible partner. Sorting puts the compatible partners in one stretch, so a stored best value answers each lookup.

## Key insight

Once the events are sorted by start time, the events that can follow a given one all lie in a tail of the list. Store the best value of each tail once. Then each event needs only one search for where its tail begins.

## Questions that lead there

1. How many ordered pairs are there for 100,000 events, and what would checking each one cost?
2. If the events are sorted by start time, which events can follow a given event?
3. What do you need to know about each tail of the list, and how often do you need it?
4. What decides where a tail begins for one event?
5. Can the best pair fail to include the most valuable event? How could you check?
6. What does the rule say about an event that starts at the exact moment another ends?

## Traps

- **Events that touch.** Ask whether an event can start at the moment another one ends. Let them run `two-touching`.
- **Largest value first.** Ask whether the best pair must include the most valuable event. Let them run `greedy-trap`.
- **One event alone.** Ask what the answer is when every pair clashes. Let them run `all-overlap`.

## Prerequisites

- Sorting by a key, and sorting pairs of numbers.
- Binary search for the first position where a condition holds.
- Storing a running best from the end of a list.
