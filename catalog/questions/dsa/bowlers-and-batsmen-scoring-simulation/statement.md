You are given the powers of some bowlers and some batsmen. Every batsman faces every bowler exactly once. Each meeting is one delivery.

<figure data-figure="question"></figure>

Two powers settle a delivery: the batsman's power `b` and the bowler's power `w`. Check these rules in order and stop at the first that holds:

1. `b >= 2 * w`: a six, worth 6 runs.
2. `w >= 2 * b`: the batsman is out.
3. `b > w`: one run.
4. Anything else, equal powers included: a dot, with no runs.

A batsman who is out still faces the remaining bowlers.

For each batsman, count the runs, the dots and the outs. His average is runs divided by outs, rounded down, or 0 if he was never out.

Return one list `[runs, dots, outs, average]` for each batsman, in the order of `batsmen`.

## Constraints

- `1 <= bowlers.length, batsmen.length <= 1000`
- `1 <= bowlers[i], batsmen[j] <= 10^4`
- All powers are integers, and a power may appear more than once.
