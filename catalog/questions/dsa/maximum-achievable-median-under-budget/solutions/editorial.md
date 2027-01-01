## Try every median from the top

Many sets of marks fit the budget, and each has its own median. We can't list them all. So turn the question round: pick a median, and ask whether the budget can pay for it.

Take a median `v`. The middle mark is at least `v` when `(N + 1) / 2` students hold `v` or more. Everyone else can stay on their lowest mark, because raising them only uses up budget.

Which students should go up? A student whose range ends below `v` can't. Lifting any other costs `v - low`, or nothing if they already start at `v` or above. So the students with the largest lows are the cheapest.

The picture below uses the fourth example. It prices a median of 7.

<figure data-figure="one-median"></figure>

One total now settles one median. If the cheapest way is over budget, no other way fits.

The simplest search starts at the highest mark anyone can take and goes down. The first median that fits is the largest. Watch the first try in the picture below: it fails because too few students can reach it, whatever the budget.

<figure data-figure="try-each"></figure>

Each try sorts up to `N` lows, which is O(n log n). There can be `C` tries, where `C` is the highest mark in `highs`. That makes O(C × n log n) time and O(n) space. With 99,999 students and marks up to 100,000, it is far too slow.

## Binary search on the median with a greedy check

The walk from the top learns only one thing from each failure. It could learn much more.

Suppose a median of `v` is too expensive. A higher one is no easier. Fewer students can reach it, or the same ones, and each must be lifted at least as far. So every median above `v` fails too.

It works the other way as well. If `v` fits the budget, no lower median can be the largest. One try in the middle therefore settles a whole side.

Keep two ends, `lo` and `hi`, around the medians that could still be the answer. Price `mid`, the middle one. If it fits, move `lo` onto it. If it doesn't, move `hi` to just below it. This is binary search on the answer.

The picture below runs it on the same example. Watch the row of medians: each try crosses out everything it settles.

<figure data-figure="halve-medians"></figure>

The walk from the top needed four tries. This needs three, and the gap grows quickly: 100,000 possible marks take at most 17 tries.

### Why it is correct

`lo` always holds a median that fits. It starts at 1, and the lowest marks alone already give that. Everything above `hi` has failed. When the two meet, one median is left, and it is the largest that fits.

The check asks for a middle mark of `v` or more, while the question wants the exact median. At the largest `v` that fits, the two agree. If the middle mark could be higher, a higher `v` would have fitted.

### Where it goes wrong

Skipping the upper ends is the common mistake. With lows 4, 3, 1, highs 4, 9, 9 and a budget of 12, it returns 5. The first student can't go above 4, so the answer is 4.

Round `mid` up. With two medians left, rounding down picks `lo` again. If it fits, `lo` doesn't move and the loop never ends.

### Cost

Each try sorts up to `N` lows, in O(n log n). The range of `C` medians halves every time, so there are about log C tries. That is O(n log n log C) time. The list of lows that reach `mid` takes O(n) space.
