## Pattern

Union-find to know which group a movie is in, and a heap for each group to keep its best movies in front. When two groups join, the smaller heap is poured into the larger one.

## Key insight

A question needs only the front few of a group, so each group keeps its movies in a heap. Joining costs little if the smaller group is the one that moves. Every movie that moves lands in a group at least twice as big, so it moves only about log n times.

## Questions that lead there

1. Show `question`. Which movies can movie 4 be recommended once all the links are in?
2. How would you answer with only the links kept? Show `rescan`, then step through it.
3. What did the last call do that the call before it had already done?
4. When does a group change? So when should the work of ordering it be done?
5. A question wants only the best few. What could a group keep, so that its best movie is always at hand?
6. Show `pops`, then step through it. Why can three entries come out when only two movies are asked for?
7. Why do the entries go back? Show `lost`, then step through it.
8. A link joins two groups, each with its own heap. Which heap would you empty, and why?
9. Show `joins`, then step through it. How big is a movie's group before it moves, and after?
10. How many times can one movie move, if its group at least doubles each time?

## Traps

- **Not putting the entries back.** Ask: "After the first question, what is left in the group's heap?" Let them run `reuse-query-trap`.
- **Taking exactly k entries.** The movie asked about may be one of them. Ask what comes off the front when the best movie is the one asked about. Let them run `example-4`.
- **Emptying the larger heap.** The answers stay right but each link moves almost the whole group. Ask how many entries move when a group of 50,000 meets a single movie. Let them run `chain-stream`.
- **Ties the wrong way round.** With equal ratings, the smaller number comes first. A heap of rating and number, both largest first, gets this wrong. Let them run `all-equal`.

## Prerequisites

- A heap: add an entry, and take the best one out, each in O(log n).
- Union-find: parents, roots, and joining two groups by their roots.
