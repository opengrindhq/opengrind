Votes come in one at a time. The `i`-th vote was cast for candidate `persons[i]` at time `times[i]`. Candidates are numbered from 0 up to `persons.length - 1`, and the times are strictly increasing.

Build an object `TopVotedCandidate` from the two arrays. It must answer queries of the form `q(t)`: which candidate was leading at time `t`? A vote cast at exactly time `t` counts. The leader is the candidate with the most votes so far. If two or more candidates are tied, the leader is the tied candidate whose most recent vote came last.

## Constraints

- `1 <= persons.length <= 5000`
- `times.length == persons.length`
- `0 <= persons[i] < persons.length`
- `0 <= times[i] <= 10^9`
- `times` is strictly increasing.
- `times[0] <= t <= 10^9` for every query.
- At most `10^4` calls are made to `q`.
