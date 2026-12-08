You have a row of piles of stones. Pile `i` holds `piles[i]` stones. One operation chooses any pile and removes half of its current stones, rounded down. For a pile holding `size` stones, that means `floor(size / 2)` stones leave the pile. The same pile may be chosen again later, once it has changed.

Apply exactly `k` operations, one after another. Return the smallest total number of stones that can remain across all the piles after the `k` operations.

## Constraints

- The number of piles is at least 1 and at most 100000.
- Each pile starts with at least 1 and at most 10000 stones.
- `k` is at least 1 and at most 100000.
