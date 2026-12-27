## Pattern

A sliding window over sorted times, with one start for each limit and a shared right end.

## Key insight

The times are sorted, so a request too old for one window end is too old for every later one. Each start only moves forward, and the count is the number of positions from the start to the current request.

## Questions that lead there

1. Show `question`. For the request at time 63, which earlier requests are inside its 60-second window?
2. Which times does the 10-second window ending at 13 cover? Is the request at time 3 inside it?
3. How would you get one request's three counts with no cleverness at all? Show `read-everything`, then step through it.
4. How many reads is that for 100,000 requests?
5. Look down the green cells. Where does each green run end? What does its left edge do from one row to the next?
6. Why can the left edge never move back?
7. If you know where a window starts, how do you get its count without reading the requests in it?
8. Can the three limits share one start? Show `moving-starts`, then step through it.
9. The fourth request at time 13 is dropped. Does the request at 63 still count it?
10. What would change if we forgot the dropped requests? Show `forgotten`, then step through it.

## Traps

- **Counting only the accepted requests.** Dropped requests still fill the windows. Ask: "How many requests have really arrived in the last 10 seconds?" Let them run `dropped-count-trap`.
- **Keeping a request that is exactly 10 seconds old.** The start must pass times equal to t minus the length, not only smaller ones. Ask which times the window ending at 10 covers. Let them run `window-edge-ten`, and `window-edge-second` for the same slip in the 1-second window.
- **Sharing one start between the limits.** The 1-second window moves the start on, and the 10-second count loses requests it needs. Let them run `ten-second-only`.
- **Adding one drop for each broken limit.** A request over two limits is still one dropped request. Let them run `dropped-count-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Counting positions in a range: from a to b there are b - a + 1.
