## Double the list one number at a time

Begin with one subset, the empty one. Take the first number. Each existing subset can stay as it is, or it can take the number. So for each subset found so far, make a copy with the number added, and keep both. After the first number there are two subsets; after the second there are four; and so on.

Walk through `nums = [4, 7]`:

| Number | Subsets before | Copies with the number | Subsets after |
|---|---|---|---|
| 4 | `[]` | `[4]` | `[]`, `[4]` |
| 7 | `[]`, `[4]` | `[7]`, `[4, 7]` | `[]`, `[4]`, `[7]`, `[4, 7]` |

Each round makes a copy of every subset that already exists, so the work in a round is the size of the list at that point. The last round is the largest, and the whole run produces 2^n subsets, each with at most n numbers. That gives O(n × 2^n) time and O(n × 2^n) space, and since the answer itself has that many numbers in it, nothing faster is possible.

The copies matter. Adding the number to a subset in place would change an answer that is already in the list.
