## Pattern

Offline queries: answer them in time order, with one sliding window over the sorted requests and a count for each server.

## Key insight

When the queries are in time order, the window only moves right, so each request joins once and leaves once. A count for each server tells us when it stops being busy.

## Questions that lead there

1. Show `question`. Which servers are busy in the shaded window, and which are idle?
2. The log never mentions an idle server with no requests. What could you count instead?
3. How would you answer one query with no cleverness at all? Show `every-request`, then step through it.
4. How many reads is that for 100,000 requests and 100,000 queries?
5. Suppose you have just answered query 5, and the next query is 7. Which requests can leave the window, and which can join?
6. What if the next query were earlier than the last one? What order of queries avoids that?
7. One request of server 1 leaves the window. Is server 1 idle now? What must you remember to know?
8. Show `moving-window`, then step through it. At each step, ask which counts change before showing the next.
9. Where does each answer go, when the queries were given in another order?
10. Show `dropped-early` up to the second step. What did this code forget?

## Traps

- **Dropping a server with its first request to leave.** Ask: "Does server 1 have another request inside?" Let them run `example-4`.
- **Counting requests instead of servers.** Two requests from one server are still one busy server. Let them run `repeat-requests`.
- **Leaving out the edges.** A request at the very start of the window is inside: run `start-edge-counts`. So is one at exactly the query time: run `example-2`.
- **Returning the answers in sorted order.** Each answer goes back to its query's own position. Let them run `example-4`.
- **Removing before adding.** A request that comes and goes between two queries stays counted for the later one. Let them run `scattered-week`.

## Prerequisites

- Sorting a list by one of its fields.
- Counting with an array or a hash map.
- Moving two positions through a sorted list.
