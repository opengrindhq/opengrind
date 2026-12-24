You are given a list `triplets`, where each triplet holds three positive integers, and one more triplet, `target`.

In one move, pick two different positions `i` and `j`. In each of the three spots, compare triplet `i` with triplet `j` and write the larger number into triplet `j`. Triplet `i` does not change.

For example, a move from `[2, 5, 1]` into `[4, 3, 1]` turns the second one into `[4, 5, 1]`.

You may make as many moves as you like, including none. Return `true` if some triplet in the list can be made equal to `target`, and `false` otherwise.

<figure data-figure="question"></figure>

The same triplet may appear in the list more than once.

## Constraints

- `1 <= triplets.length <= 10^5`
- `triplets[i].length == 3` and `target.length == 3`
- `1 <= triplets[i][j], target[j] <= 1000`
