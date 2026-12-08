You've just joined the team that runs the leaderboard for an online game. When a game ends, the game sends the player's score to this service, and the game's screens ask it where players stand.

Players have reported wrong standings. Moderators also want to take cheaters off the board, and on busy evenings the service can't keep up.

The tests call the `Leaderboard` class in `{{path:leaderboard}}`:

- `Leaderboard()` makes an empty board.
- `{{sig:submit}}` takes the score of one finished game.
- `{{sig:rank}}` returns the player's place: 1 for the leader, 2 for the next, and so on, or 0 for a player who isn't on the board.
- `{{sig:top}}` returns the first k entries, best first, or all of them when the board is shorter. A k of 0 or less gives an empty list.
- `{{sig:around}}` returns the entries from `distance` places above the player to `distance` places below, the player included, cut short at the top and bottom of the board. A player who isn't on the board, or a negative distance, gives an empty list.

The rules:

- A player's score on the board is their best submission. A submission that doesn't beat it changes nothing.
- A player is on the board from their first submission. Scores are integers from -1,000,000,000 to 1,000,000,000, so 0 and negative scores count like any other. A score outside that range is ignored.
- Higher scores come first. Between equal scores, the player who reached that score first is ahead. Sending a score you already have doesn't count as reaching it again.
- A player id is 1 to 20 letters, digits, `_` or `-`. Ids compare exactly, so `Ana` and `ana` are two players. A submission under any other id is ignored.
- An entry reads as the id, a space and the score, such as `"ana 120"`.

Run the tests to see where things stand.
