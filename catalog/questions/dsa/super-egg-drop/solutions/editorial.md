## Try every first drop

The hard part is choosing the floor. A low floor teaches you little when the egg survives. A high floor costs an egg when it breaks.

So try every floor for the next drop. Say `f` floors are left and you drop from floor `x` of them. If the egg breaks, the answer is among the `x - 1` floors below, with one egg fewer. If it survives, `f - x` floors are left above, with the same eggs. Either way it is the same question again, only smaller.

We need the drops to be enough whatever happens, so each floor costs its worse outcome, plus this drop. Keep the floor with the smallest cost. Store each answer in a table, so it is worked out once.

Step through the picture, which has 2 eggs and 6 floors. Watch the last step. The blue numbers rise and the orange ones fall, and floor 3 is where the worse of the two is smallest.

<figure data-figure="first-drop"></figure>

The base cases matter. No floors cost 0 drops. Floors with no egg cost ∞, because `f` can't be found. That is why one egg has to climb from floor 1, one floor at a time.

This is correct, because every first floor is tried. But there are `k × n` cells, and each tries up to `n` floors. That is O(k × n²) time and O(k × n) space. With 100 eggs and 10,000 floors it is about 5 billion floors to try.

## Count the floors each drop covers

Most of that work goes into finding the best floor. Turn the question around and nobody has to look for it. Fix the number of drops, and ask how tall a tower they can settle.

Settling a tower means finding `f` in it, whatever happens. Think about the first of `m` drops. If the egg breaks, the drops left must settle the floors below with one egg fewer. If it survives, they must settle the floors above with the same eggs. Both heights are already known from `m - 1` drops. So make each part as tall as it can be, and add the floor in between:

`covered[j] = covered[j - 1] + 1 + covered[j]`

Step through the picture. The tower shows the sum, and the tinted cells one row up show where its two parts come from.

<figure data-figure="one-more-drop"></figure>

No plan can do better. A taller part below or above would be more than the remaining drops can settle. Add drops until `covered[k]` reaches `n`.

One row is enough, if you go from `k` eggs down to 1. Going up reads `covered[j - 1]` after this drop has already changed it. With 2 eggs and 2 floors, that returns 1 instead of 2.

There is one update for each egg at each drop. That is O(k × answer) time and O(k) space.

## Binary search the number of drops

Can we get the height for `m` drops without building every row before it? We can, by counting how a plan may end.

Step through this plan for 2 eggs and 6 floors. Each end is one place `f` can be.

<figure data-figure="which-drops-break"></figure>

Two places for `f` can't share the same breaks, or we couldn't tell them apart. So count the ways to choose which drops break an egg. With `m` drops, there are C(m, i) ways to choose `i` of them. At most `k` can break. The one end with no break is the top floor, so the rest give the height:

`floors = C(m, 1) + C(m, 2) + ... + C(m, k)`

This is the same number the table reaches. In the table, a height is the sum of two cells one row up, plus one, and these sums grow in the same way.

More drops never settle fewer floors. So if `mid` drops are enough, every larger count is too. If they are not, every smaller count fails as well. That lets us binary search the smallest count that is enough.

Step through it with 2 eggs and 10 floors.

<figure data-figure="halve-counts"></figure>

Compare with `>=`. Four drops settle exactly 10 floors, and that is enough. A strict `>` returns 5.

Each C(mid, i) comes from the one before it, with one multiplication and one division. Stop adding once the sum reaches `n`, which also keeps the numbers small.

One check takes at most `k` additions, and there are about log n checks. That is O(k × log n) time and O(1) space. For this question's limits the second approach is fast too. This one pulls ahead when there are few eggs and very many floors.
