## Pattern

A simulation of jobs arriving on a ring of servers, where each arrival needs a fast answer about which servers are free.

## Key insight

Each request needs two answers: which servers have finished by its arrival time, and which free server comes first from its preferred number, wrapping around if needed. Release finished servers in finish-time order as time moves on, and track free servers by number so the next one can be found quickly. Then no request has to check every server.

## Questions that lead there

1. If you handled one request at a time, how would you decide which server takes it? What would that cost with 100,000 requests and 100,000 servers?
2. Before a request arrives, which servers could still be busy? Which ones are certainly free?
3. When does a server become free again? How could you know that without rechecking every server each time?
4. Once you know the free servers, how do you find the first one at or after the preferred number? What happens when none is above it?
5. Which of those two lookups is slow in a plain list? What kind of structure answers how many free servers lie below a number?
6. How would that structure change when a server becomes busy, and when it becomes free again?

## Traps

- **Strict release.** The candidate treats a server as free only once its finish time is strictly past. Ask: at the instant a request arrives, has the server's job already ended? Let them run `release-on-arrival`.
- **No wrap.** The candidate searches upward from the preferred server and drops the request if nothing is free above it. Ask: what should happen when the preferred server is busy and the only free server has a lower number? Let them run `wrap-needed`.
- **Counting turns by handled requests.** The candidate moves the preferred server using how many requests have been served so far. Ask: does a dropped request still have a place in the list? Let them run `dropped-keeps-turn`.

## Prerequisites

- Processing events in time order with a priority queue.
- Prefix counts over a list of 0 and 1 flags.
- Modulo arithmetic for positions on a ring.
