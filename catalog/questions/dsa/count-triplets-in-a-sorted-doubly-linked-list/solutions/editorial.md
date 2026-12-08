## Try every triplet

Copy the values into a list. Check every set of three positions, and count the sets whose values add up to `x`. This is correct, and it is simple. With up to 1000 nodes, though, there are about 166 million triplets to check. Time is O(n^3) and space is O(n).

## Fix the first node, then close in from both ends

Take each node in turn as the first of the triplet. For that first node, the other two must add up to `x` minus its value. Put one pointer on the node after it, and one on the tail. The tail is found once by walking `next` to the end.

Look at the sum of the first node and the two pointers:

- If it equals `x`, count the triplet. Move both pointers inward, the front forward and the tail back with `prev`.
- If it is too small, move the front pointer forward. Only a larger front value can help.
- If it is too big, move the tail back. Only a smaller back value can help.

The pointers stop when they land on the same node, or when the front would pass the tail. Each step rules out one node for this first node, so one pass is enough. Time is O(n^2) and space is O(1).

## Walk through example 1

Take the values `-4, -1, 0, 2, 5, 9` with `x` equal to 4.

First node `-4`: the front is `-1` and the tail is `9`. The sum is 4, so count 1. Move the front to `0` and the tail to `5`. The sum is 1, too small, so the front moves to `2`. The sum is 3, still too small, and the front moves to `5`. Both pointers are on `5`, so stop.

First node `-1`: the front is `0` and the tail is `9`. The sum is 8, too big, so the tail moves to `5`. The sum is 4, so count 2. The front moves to `2` and the tail moves back to `2`. Both pointers are on the same node, so stop.

The other first nodes leave no pair that adds up to the rest, so the answer is 2.
