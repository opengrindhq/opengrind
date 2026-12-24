## Check every triple

We need three values: a low one, then a high one, then a middle one. Height decides one order and position decides another, and both must hold at once.

The simplest way is to test every three positions `i < j < k`. A triple fits when `nums[i] < nums[k] < nums[j]`. The picture below does this on the first example. The shaded band runs from the first value up to the second, and the third must end inside it.

<figure data-figure="every-triple"></figure>

No triple is skipped, so the answer is right. But three nested loops take O(n³) time, with O(1) space. A list of 200,000 values has over a thousand trillion triples.

## Fix the high value and scan after it

One of the three choices is easy. Fix the high value at position `j`. The low value must come before it, and the lowest one there is the best: it leaves the widest band for the middle value. So we carry the smallest value seen so far, and one loop is gone.

The picture below fixes one high value per step. Watch the band drop when a lower value has gone by. The grid beside it shows how many later values each step may look at.

<figure data-figure="middle-scan"></figure>

If any pattern uses this high value, the lowest value before it works too, so nothing is missed. Each high value may look at everything after it. That is O(n²) time and O(1) space, and still about 20 billion looks for 200,000 values.

## Scan from the right with a stack

The slow part is looking for the middle value again for each high one. So walk from right to left, and remember the best middle value instead.

A value can be the middle one once a bigger value stands somewhere on its left. That bigger value is its high one. Then only a low value is missing, further left. Any value below the middle one will do, so the largest middle value is the best to keep: whatever is below a smaller one is below it too.

We find it with a stack of the values that have met no bigger one yet. When a bigger value arrives, it pops every smaller one, and `middle` keeps the last value popped. In the picture below, the shading reaches up to `middle`. The answer appears the moment a value ends inside the shading.

<figure data-figure="best-middle"></figure>

The pops come in rising order, because the smallest value is always on top. And a value goes on the stack only when it is not below `middle`. So the last value popped is always the largest so far, and `middle` never falls. A stack kept in order like this is called a monotonic stack.

The next picture is the same walk beside the grid of pairs. It shows why so few pairs need a look.

<figure data-figure="skipped-pairs"></figure>

### Why nothing is missed

Take any pattern. Its high value pops its middle value, unless a bigger value nearer to it did so first. Either way, `middle` is at least that high before the walk reaches the low value. So the low value is below `middle`, and we return `true`.

The other way round, `middle` always has a bigger value on its left that we have passed. A value below `middle` comes before both, so the three make a real pattern.

Equal values are the trap. A value equal to the top must not pop it, because it is not bigger. Popping with `<=` returns `true` for `[1, 3, 3]`, where the answer is `false`.

### Cost

Each value is pushed once and popped at most once, so the whole walk is O(n) time. The stack holds every value when the list never falls from left to right, so it is O(n) space.
