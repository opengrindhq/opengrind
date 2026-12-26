A list `nums` of whole numbers has even length. Numbers may repeat. Two players take numbers out of it, one round at a time, until the list is empty.

Each round has two moves, in this order:

- Alice removes the smallest number still in `nums`.
- Bob then removes the smallest number still in `nums`.

Every removed number goes into a result list `arr`, which starts empty. Within a round, Bob's number goes into `arr` first, then Alice's.

Return `arr`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `nums.length` is even.
