## Pattern

Process events in time order, and within each moment treat the simultaneous events as a small graph that spreads from the people who already know.

## Key insight

The secret moves forward in time, so each moment can be handled on its own. At one moment, anyone who already knows the secret can pass it along a whole chain of meetings. A single search from everyone who knows, over just that moment's meetings, finds exactly the people who learn it then.

## Questions that lead there

1. Can the secret travel backwards in time? What does that say about a meeting that happens before anyone knows?
2. If two meetings share a moment, does their order in the list matter?
3. For one moment, what does the set of meetings look like? Which people can pass the secret, and to whom?
4. Once a person hears the secret at that moment, can they tell someone else in the same moment?
5. How would you find everyone reached from the people who already know, using only that moment's meetings?
6. How do you keep the total work low when there are many moments?

## Traps

- **One pass in list order.** Ask: "If the meeting that spreads the secret is listed last, who hears it?" Let them run `same-moment-reversed`.
- **Ignoring the times.** Ask whether a meeting before anyone knows the secret can pass anything on. Let them run `early-meeting`.

## Prerequisites

- Sorting records by one field.
- Searching a graph from several starting points at once.
- Keeping a list of visited people so each one is handled once.
