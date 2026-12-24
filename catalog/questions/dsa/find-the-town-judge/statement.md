A town has `n` residents, labelled 1 to `n`. One of them may be the town judge.

The judge trusts nobody, and everybody else trusts the judge.

You are given `trust`, a list of pairs. Each pair `[a, b]` means resident `a` trusts resident `b`. If a pair is not in the list, `a` does not trust `b`.

Return the judge's label, or `-1` if there is no judge. In a town of one, that resident is the judge.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `0 <= trust.length <= 10^4`
- `trust[i].length == 2`
- `1 <= a, b <= n` and `a != b` for every pair
- No pair appears twice.
