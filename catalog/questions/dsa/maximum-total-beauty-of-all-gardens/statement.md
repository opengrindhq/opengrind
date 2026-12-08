Alice tends `n` gardens. She wants to plant flowers so that her gardens together score as high as possible.

`flowers[i]` is the number of flowers already growing in garden `i`. Flowers that are already planted cannot be removed. In total she may add no more than `new_flowers` flowers, spread over any gardens she likes.

A garden counts as finished once it holds at least `target` flowers. The score adds up the finished gardens times `full`, plus the smallest flower count among the unfinished gardens times `partial`. When no garden is unfinished, that second part is 0.

Return the best score she can reach, given that she may plant no more than `new_flowers` flowers.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `flowers`
- `1 <= flowers[i] <= 10^5`
- `1 <= target <= 10^5`
- `1 <= new_flowers <= 10^10`
- `1 <= full, partial <= 10^5`
