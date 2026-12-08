## Pattern

Answering many range questions over one row. Build a table once, then answer each question by subtracting two entries.

## Key insight

For a window, the counted plates are exactly those between the first candle inside the window and the last one. Those two candles are found from tables built once, and the plates between them come from a running count. So each query costs a few lookups, and scanning the window is never needed.

## Questions that lead there

1. For a query, which candles decide which plates count? Are they inside the query?
2. What is the first candle inside a window starting at `l`? What is the last one inside a window ending at `r`?
3. How many plates lie strictly between two positions, if you already know how many plates come before each position?
4. What happens when the two candles do not exist, or the first is not before the last?
5. What must a plate have to count, on each side?
6. If you had to answer many queries, what could you build once and reuse?

## Traps

- **Taking the candle before the window as the left end.** Ask: "Is that candle inside the query?" Let them run `outside-trap`.
- **Forgetting the candle on the right.** Ask: "What stops plates at the end of a query from counting?" Let them run `no-right-trap`.

## Prerequisites

- Running counts over an array.
- Scanning a string once, and remembering the last position of a character.
- Reading a query as an inclusive range.
