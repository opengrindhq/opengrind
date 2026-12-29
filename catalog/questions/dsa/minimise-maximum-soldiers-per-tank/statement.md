There are `N` battalions, and battalion `i` has `soldiers[i]` soldiers. You have `M` tanks, given as `tanks`, with at least one for each battalion.

Share out all `M` tanks. Every battalion gets one or more whole tanks. A battalion's ratio is its number of soldiers divided by its number of tanks.

<figure data-figure="question"></figure>

Return the smallest possible value of the largest ratio over all battalions. It may be a fraction. An answer is accepted if its absolute or relative error is at most 0.000001.

## Constraints

- `1 <= soldiers.length <= 1000`
- `soldiers.length <= tanks <= 10000`
- `1 <= soldiers[i] <= 1000000`
