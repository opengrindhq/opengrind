## Scan every block of three

A block is the three characters starting at position `i`, for every `i` from 0 up to `n - 3`. Check whether all three characters match. If they do, the block is good. Keep the largest good block seen so far, and return it at the end, or an empty string if no block was good.

Every block has the same length, so comparing two blocks as text gives the same order as comparing their numbers. Leading zeros are safe for the same reason: `000` and `999` compare correctly.

Each position is checked once, so this takes O(n) time with O(1) extra space.

Walk through `1222333111`. At position 1, the block `222` is good, so the best is `222`. At position 4, the block `333` is good and larger, so the best becomes `333`. At position 7, the block `111` is good but smaller, so the best stays `333`. The other blocks mix digits and are skipped. The answer is `333`.

A run of four or more equal digits contains several blocks, and the scan sees each of them. That is why a run is never skipped.
