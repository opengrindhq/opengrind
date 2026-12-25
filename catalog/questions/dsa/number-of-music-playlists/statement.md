You have `n` different songs and want a playlist of exactly `goal` plays. A playlist counts only if it follows both rules:

- Every song plays at least once.
- A song may play again only after at least `k` other different songs have played since its last play.

Two playlists are different if any play in the same place is a different song. Return the number of playlists that count, modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `0 <= k < n <= goal <= 100`
