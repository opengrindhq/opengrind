Notes are played in a fixed order. Each note is a key, given as an integer position `notes[i]`, where a higher number means a key further to the right.

One hand position can play a run of notes in a row, as long as all of their keys fit within a span of `k`. That means the highest key minus the lowest key among them is at most `k`. To play a note that does not fit, the hand must be lifted and moved to a new position. The first position costs nothing.

Return the fewest hand lifts needed to play every note in order.

## Constraints

- `1 <= notes.length <= 10^5`
- `0 <= notes[i] <= 10^4`
- `0 <= k <= 10^4`
