A small town has `n` residents, labelled 1 to `n`. One of them may secretly be the town's judge.

A judge has two properties. The judge trusts nobody, and everybody else trusts the judge.

You are given `trust`, a list of pairs `[a, b]`, each meaning resident `a` trusts resident `b`. A pair that is not in the list means no trust.

Return the label of the judge, or -1 if there is no judge. If the town has just one resident, that resident is the judge, since there is nobody else who needs to trust them.

## Constraints

- `1 <= n <= 1000`
- `0 <= trust.length <= 10^4`
- `trust[i].length == 2`
- `1 <= a, b <= n` and `a != b` for every pair
- No pair appears twice.
