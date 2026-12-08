There are `M` bowlers and `N` batsmen, and each player has a whole-number power. Every batsman faces every bowler exactly once, giving `M * N` deliveries.

To settle one delivery, compare the batsman's power `b` with the bowler's power `w`. Test these cases in this order and stop at the first that applies:

- `b >= 2 * w`: a six, worth 6 runs.
- `w >= 2 * b`: the batsman is dismissed.
- `b > w`: one run is taken.
- anything else, including equal powers: a dot ball with no runs.

For each batsman, tally the runs, the dot balls, the dismissals, and a mean. The mean is runs divided by dismissals, rounded down; with no dismissals it is 0.

Return one `[runs, dots, outs, average]` list for each batsman, in input order.

## Constraints

- `1 <= bowlers.length <= 1000`
- `1 <= batsmen.length <= 1000`
- `1 <= power <= 10^4` for every bowler and every batsman
