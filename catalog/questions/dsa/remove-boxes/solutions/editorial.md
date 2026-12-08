## Try every removal order

Any block of touching boxes that share a colour can go first. Remove it, score its square, and solve what is left the same way. Keep the best total over all choices. Every order of rounds is a valid play, so this finds the best one.

The number of orders grows roughly as the factorial of the number of boxes. Even 20 boxes is too many: O(n!) time.

## Stretches with a carried count

Look at the first box, colour `c`. Two things can happen to it.

1. It is removed with whatever is stuck to its front, as one block. That scores `(carried + 1)²` and leaves the rest of the row.
2. It is joined with a later box of colour `c` at position `m`. Everything between them must be cleared first, on its own. Then the first box and the box at `m` meet, and the joined block carries one more box into the stretch that starts at `m`.

So a stretch is described by three numbers: where it starts, where it ends, and how many boxes of its first colour are already joined in front of it. Store the best score for each such state. Each state tries at most `n` partners, so the work is O(n⁴) time and O(n³) space.

Take `6, 5, 6, 5` (answer 6). Let `f(l, r, k)` be the best score for boxes `l` to `r` with `k` boxes carried in front.

- Join the first 6 with the 6 at position 2. Clear the 5 in between: `f(1, 1, 0) = 1`. Then `f(2, 3, 1)`: the two 6s score `2² = 4`, then the 5 scores 1. That is 5.
- The total is `1 + 5 = 6`.

Complexity: O(n⁴) time, O(n³) space. With 100 boxes both fit within the limits.
