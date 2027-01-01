## Try every cutoff

The list may hold only a few values, but `X` can be any integer. It doesn't have to be in the list. So which `X` should we even look at?

Only the numbers from 1 to the largest value. If `X` is less than 1, no value is below it, but we need at least one. If `X` is more than the largest value, nothing is at or above it, and we need at least one there too.

So try each of those numbers. Count the values below `X`. The rest are at or above it. If the two counts are `b` and `a`, this `X` is valid.

The picture below does this for `[9, 2, 7, 3, 1]` with `a = 2` and `b = 3`. Watch the colours: three blue and two orange means `X` works.

<figure data-figure="every-cutoff"></figure>

Each `X` reads the whole list. With `m` for the largest value, that is O(n × m) time and O(1) space. The largest value can be a billion, so this is far too slow.

But look at the bottom row when it ends. The valid `X` stand together, with failures on both sides. If we knew where that run starts and ends, we wouldn't need to try anything.

## Sort and take the gap at the boundary

Whatever `X` is, the values below it are always the smallest ones in the list. So if exactly `b` values are below `X`, they must be the `b` smallest. Sorting the list puts those first.

Now only two values matter:

- `lower`, the largest of the `b` smallest. It must be below `X`, and then so are all the smaller ones.
- `upper`, the next value after it. It must not be below `X`, and then neither are all the larger ones.

So `X` is valid exactly when `lower < X <= upper`. In the picture, each of the two values crosses out one end of the row of choices.

<figure data-figure="two-values"></figure>

How many integers are left? There are `upper` numbers from 1 to `upper`. The first `lower` of them are out. That leaves `upper - lower`.

With positions counted from 0, `lower` is `values[b - 1]` and `upper` is `values[b]`. The code never needs `a`, because `a` is always `n - b`.

### Where it goes wrong

`upper` itself is a valid `X`. It is equal to `X`, not less than it, so it is on the right side. Counting only the numbers strictly between the two values gives one too few. For `[1, 2, 3]` with `a = 1` and `b = 2`, that returns 0, but `X = 3` works and the answer is 1.

Skipping the sort fails too. For `[30, 10, 20]` with `b = 1`, the first two values are 30 and 10, and the code returns -20. The right pair is 10 and 20, so the answer is 10.

### Cost

Sorting takes O(n log n) time. The two lookups and the subtraction take constant time. The sorted copy uses O(n) space, and it leaves the caller's list as it was. How large the values are makes no difference now.
