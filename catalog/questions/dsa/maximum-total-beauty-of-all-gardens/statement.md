Alice tends `n` gardens. `flowers[i]` is the number of flowers growing in garden `i`. She may plant at most `new_flowers` more, in any gardens she likes. Flowers already growing can't be removed or moved.

A garden is **finished** when it holds at least `target` flowers. The score has two parts:

- each finished garden adds `full`;
- the unfinished garden with the fewest flowers adds that number of flowers times `partial`. If every garden is finished, this part is 0.

Return the highest score she can reach.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `flowers`
- `1 <= flowers[i] <= 10^5`
- `1 <= target <= 10^5`
- `1 <= new_flowers <= 10^10`
- `1 <= full, partial <= 10^5`
