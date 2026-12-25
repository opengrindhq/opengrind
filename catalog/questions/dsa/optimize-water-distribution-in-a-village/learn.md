## Pattern

Minimum spanning tree with one added box: when some choices start from nothing, link them all to a source.

## Key insight

A well is a line from a source to its house. Then every choice is a line, and the cheapest line that joins two groups is always safe.

## Questions that lead there

1. Show `question`. What are the two ways to bring water to house 2?
2. Can each house just pick its cheaper way? Show `each-alone`, then step through it.
3. Who pays for the pipe between houses 2 and 3, and who brings the water?
4. A pipe joins two houses. What could a well join? Show `source` with the village only, then add the source and its lines.
5. When does a house have water in this picture? Now show the green chain.
6. Some lines are already chosen. When is one more line useless, even a cheap one?
7. Which useful line would you choose first, and which after that? Show `scan`, then step through it.
8. The first line chosen brings no water to anyone. Why is it still a good choice?
9. Could the cheapest join cost you more later? Show `swap` up to the full plan. Then add the cheapest join, and ask which line can go.
10. If a line is useless now, can it become useful later? So what order lets you read each line once?
11. How can you tell quickly that two boxes are in one group? Show `cheapest-first`, then step through it.

## Traps

- **Each house on its own.** Ask: "If both houses would rather pay for the pipe, who digs?" Let them run `trap-local-greedy`.
- **One well for everyone.** Ask what happens to a house that no pipe reaches. Let them run `trap-single-well`.
- **A well at every house, then pipes on top.** Ask what the second well is for when a free pipe joins both houses. Let them run `edge-free-pipe`.
- **Too few boxes.** The source is a box too, so the parents need one more place than there are houses. Ask how many boxes there are for two houses. Let them run `edge-two-houses`.

## Prerequisites

- Sorting by a key.
- What it means for two houses to be linked through others.
- Union-find helps, but the lesson builds it from the group labels.
