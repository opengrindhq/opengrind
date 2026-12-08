Your music player holds `n` different songs. For a trip you want a playlist of exactly `goal` plays. A song may appear more than once.

The playlist must follow two rules:

- No song can be left out: each one appears at least once.
- Replaying a song needs at least `k` other distinct songs to have come up since its previous play.

Return how many different playlists are possible, modulo `10^9 + 7`.

## Constraints

- `0 <= k < n <= goal <= 100`
