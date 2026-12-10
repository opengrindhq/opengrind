## One list of every listener

Keep a single list of every listener of every event, each entry holding its event name, its id and whether it is a once listener, in the order added. subscribe and once append. off walks the list and deletes the first entry with the right event and id. emit collects the ids of the asked event in order, then drops that event's once entries. listener_count counts the event's entries.

It is correct because one list in the order added is also in the order added for each event on its own. The cost is that every off, emit and listener_count walks all listeners of all events: `O(L)` per call for `L` listeners in all, and `O(L)` space. With up to `10^5` calls and tens of thousands of listeners attached at once, that is too slow for the largest tests.

## A map from each event to its own list

Keep a map from event name to that event's listeners, in the order added, each entry marked once or not. subscribe and once append to the event's list. off finds the first entry with the id, removes it and returns true; an unknown event or a missing id returns false. emit copies out every id in order, then builds a new list holding only the entries not marked once. listener_count is the list's length, or 0 for an unknown event.

It is correct because events are independent, and an append-only list keeps exactly the order emit must report. Repeated ids are separate entries, so they run and count separately, and off stops at the earliest match. Building the kept list in one pass avoids skipping entries the way deleting in place would.

subscribe, once and listener_count are `O(1)`. off and emit are `O(k)` for `k` listeners of that event, at most `10^3`. Space is `O(L)`.

Walking through Example 1 on the event click:

| Call | Listeners after it | Returns |
|---|---|---|
| subscribe(click, 3) | 3 | null |
| once(click, 8) | 3, 8 (once) | null |
| subscribe(click, 5) | 3, 8 (once), 5 | null |
| listener_count(click) | 3, 8 (once), 5 | 3 |
| emit(click) | 3, 5 | [3, 8, 5] |
| emit(click) | 3, 5 | [3, 5] |
| listener_count(click) | 3, 5 | 2 |
