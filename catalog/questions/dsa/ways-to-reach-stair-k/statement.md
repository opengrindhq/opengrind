Alice is on an endless staircase whose lowest stair is numbered 0. She starts on stair 1 with a counter `jump` set to 0, and she wants to stand on stair `k`.

From stair `i`, she may use either operation:

- Step down to stair `i - 1`. She cannot do this from stair 0, and she cannot do it right after another step down.
- Jump up to stair `i + 2^jump`. Then `jump` goes up by 1.

A way is a sequence of operations (possibly none) that ends with Alice standing on stair `k`. She may reach stair `k`, keep going, and come back to it later, and every such arrival is a different way. Standing on stair `k` at the start counts too, as the way with no operations. Return the total number of ways she can reach stair `k`.

## Constraints

- `0 <= k <= 10^9`
