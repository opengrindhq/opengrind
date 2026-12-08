## Pattern

Find the one item that is never the start of anything, using a lookup set built in one pass.

## Key insight

The destination is the only city with no path leaving it. So any ending city that never begins a path is the destination, and you only need a quick membership check to find it.

## Questions that lead there

1. What is special about the last stop of a trip, compared with every other city?
2. Can you tell whether a city has a path leaving it without searching all the paths for each city?
3. Does the order of the paths in the list tell you anything about where the trip ends?
4. Should two names that differ only in case be treated as one city?

## Traps

- **Trusting the last path.** Ask where the trip ends if the paths are listed in reverse. Let them run `reverse-input-order`.
- **Folding case.** Ask whether Paris and paris are one city. Let them run `case-sensitive`.

## Prerequisites

- Sets or dictionaries for fast membership checks.
- Reading pairs out of a list of lists.
