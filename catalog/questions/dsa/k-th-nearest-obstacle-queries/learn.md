## Pattern

Top k with a max-heap: keep the k nearest so far, and let the farthest of them leave when one too many arrives.

## Key insight

Obstacles are never removed. So once k others are nearer than an obstacle, it can never be in place k again. Keep only the k nearest. The farthest of them is the answer, and a max-heap has it on top.

## Questions that lead there

1. Show `question`. After the third query, what are the three distances, and which is in place 3?
2. What should the answer be after the first two queries, and why?
3. What is the plainest way to answer every query? Show `sort-again`, then step through it.
4. Step to the last query of `sort-again`. How many of the four distances are new? What does one query cost with 200,000 distances?
5. Three obstacles are nearer than the one 8 away. Could a later query ever put that one in place 3?
6. So which obstacles are worth keeping? Of those, which one is the answer?
7. You keep k, and one more arrives. Which one leaves? Which structure has that one on top?
8. Show `keep-k`, then step through it. Before the last step, ask what will happen to (4, -4).
9. Show `farthest-leaves`. Before (1, 1) arrives, ask which obstacle will leave, and what the new answer is.
10. What if the nearest left instead? Show `wrong-end` and step to (2, 0). When (0, 5) comes next, which obstacle is on top, and which is really in place 2? Then step on.
11. Back in `farthest-leaves`: why can the blue band never rise?
12. What does each query cost now, and how much is kept?

## Traps

- **Letting the nearest leave.** A min-heap keeps the k farthest. Let them run `farthest-wins-trap`.
- **Adding x + y without the absolute values.** Opposite signs cancel out. Let them run `negative-quadrant`.
- **Answering before k are kept.** The top exists, but place k is still empty, so the answer is -1. Let them run `exactly-k-obstacles`.
- **Dropping equal distances.** Each obstacle takes its own place. Let them run `ring-of-four`.
- **Only checking the newest obstacle against the answer.** When the farthest leaves, the next answer may be one that came earlier. Let them run `typical-mix`.

## Prerequisites

- Absolute value, and the distance |x| + |y|.
- Sorting and what it costs.
- A heap: it has its largest (or smallest) item on top, and pushes or pops one in O(log n).
- Your language's heap. Python's `heapq` has the smallest on top, so push each distance negated. JavaScript has none built in, so you write a small one.
