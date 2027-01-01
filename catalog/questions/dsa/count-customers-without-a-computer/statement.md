People visit a room with `k` computers. The array `arr` lists their visits in order, one number per person. Every number appears exactly twice: first when the person arrives, then when they leave.

All `k` computers are free at the start. A person who arrives takes a free computer if there is one. If every computer is busy, they are turned away at once and never get one, even if a computer comes free before their number appears again.

A person who has a computer keeps it until their number appears the second time. Then it is free for the next arrival. The second number of a person who was turned away changes nothing.

<figure data-figure="question"></figure>

Return how many people are turned away.

## Constraints

- `2 <= arr.length <= 200000`, and every number appears exactly twice
- `1 <= arr[i] <= 100000`
- `1 <= k <= 100000`
