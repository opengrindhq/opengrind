Alice stands on stair 1 of a staircase that starts at stair 0 and goes up forever. She has a counter `jump`, which starts at 0. She wants to stand on stair `k`.

From stair `i`, she can make one of two moves:

- **Step down** to stair `i - 1`. She can't do this from stair 0, or right after another step down.
- **Jump up** to stair `i + 2^jump`. Then `jump` goes up by 1.

<figure data-figure="question"></figure>

A way is a sequence of moves that ends with Alice on stair `k`. She may pass through stair `k`, move on and come back. Each time she is on stair `k`, the moves so far count as one more way. If she starts on stair `k`, making no moves is a way too.

Return the number of different ways she can reach stair `k`. If there are none, return 0.

## Constraints

- `0 <= k <= 10^9`
