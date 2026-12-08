## Pattern

Scan once, keeping a count of the opening brackets that are still waiting for their pair.

## Key insight

Closing brackets come in pairs. A lone closing bracket costs one insertion when a bracket is waiting and two when none is. Every bracket still waiting at the end costs two more.

## Questions that lead there

1. Walk through a short string by hand. Which closing bracket can you decide about without looking further along?
2. A closing bracket with nothing after it: what does it still need, and where can that go?
3. When a pair of closing brackets arrives, what must already be waiting for it?
4. Do you need to remember which opening bracket is waiting, or only how many?
5. What does each opening bracket still waiting cost once the string ends?

## Traps

- **Comparing the counts.** The order matters. Let them run `count-trap`.
- **Treating a lone closing bracket as a full match.** Let them run `single-close-trap`.
- **Charging one for a lone closing bracket with nothing waiting.** It needs an opening bracket in front and a closing one after. Let them run `lone-close`.

## Prerequisites

- Matching brackets with a running count.
- Reading a string one character at a time, with a look at the next one.
