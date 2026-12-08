## Pattern

Each item reaches some others, and a reached item can reach more. Count how far the chain of reaches goes from each possible start, and keep the largest.

## Key insight

Whether bomb `i` sets off bomb `j` depends only on the two positions and the radius of `i`. That is a fixed one-way link. From any start, the bombs that go off are exactly those reachable along links, so a search from each bomb answers the question.

## Questions that lead there

1. If bomb A sets off bomb B, what does that tell you about bomb B's circle?
2. Does bomb B set off bomb A too? Does it have to?
3. How would you find every bomb a start can set off, once it is set off?
4. How many starts do you need to try, and how much work is each one?
5. Is a bomb sitting exactly on the edge of a circle inside it?

## Traps

- **Two-way blasts.** Ask whether a small bomb inside a big one's circle sets off the big one. Let them run `undirected-trap`.
- **Starting one search after another.** Ask what happens if a bomb reached by an earlier start is skipped by a later one. Let them run `small-listed-first`.
- **The edge.** Ask whether a bomb exactly at the radius goes off. Let them run `edge-reach`.
- **Overflow.** Ask how large the squared distance can get with coordinates up to a hundred thousand. Let them run `far-apart-overflow`.

## Prerequisites

- Squared distances between two points, so no square roots are needed.
- Graphs as lists of links, and searching them from a start.
- Counting the size of a search's reach.
