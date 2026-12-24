You have some ribbons. `ribbons[i]` is the length of ribbon `i`.

You may cut a ribbon into pieces of whole-number lengths, or leave it whole. You can't join two ribbons or two pieces. Anything you don't use is thrown away.

<figure data-figure="question"></figure>

Find the longest whole-number length `x` that lets you get at least `k` pieces, each exactly `x` long. Return `x`, or `0` if no length gives enough pieces.

## Constraints

- `1 <= ribbons.length <= 10^5`
- `1 <= ribbons[i] <= 10^5`
- `1 <= k <= 10^9`
