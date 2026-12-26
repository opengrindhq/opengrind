## Try every start in turn

The total can sink in the middle of the list, so looking at the final sum is not enough. A start has to survive every addition.

The direct way is to test the starts one by one. Begin with 1, walk the list, and give up on the start as soon as a total falls below 1. Then try the next one. The first start that survives is the smallest, because every smaller one failed.

The picture below does this for the first example, `nums = [2, -5, 1, 3]`.

<figure data-figure="try-starts"></figure>

For `n` numbers this takes up to `n` additions for each start, which is O(n × answer) time and O(1) space. With 100 numbers of -100 the answer is 10,001. The limits here are small enough for that, but nearly all the work goes into starts that fail.

## Walk the list once

Look at the grid again. Each row is the row above with 1 added to every total. So the starts don't need separate walks. One walk from 0 shows the shape of the totals, and the start only lifts that shape.

The lowest total is the hardest to lift. Once it reaches 1, every other total is at least 1 too. So the start is the gap from the lowest total up to 1, which is `1 - lowest`.

In the next picture the green band is that gap. Watch when it grows.

<figure data-figure="gap"></figure>

### Why it's correct

A start of `s` makes every total `s` higher than it is from 0. All of them are at least 1 exactly when the lowest one is. That needs `s` to be at least `1 - lowest`.

The start itself must also be at least 1. We cover that by letting `lowest` begin at 0, the total before any number is added. Then `lowest` is never above 0, and `1 - lowest` is never below 1. A list such as `[10, 20]` never sinks, so its answer is 1.

### Ways to get it wrong

**Using the smallest number.** It is tempting to return 1 minus the smallest number, or 1 if that is larger. But the total depends on everything added before it, not on one number. The picture below runs our one walk on `[4, -6, 5]`, where this idea asks for too much.

<figure data-figure="smallest-number"></figure>

It can also ask for too little. On `[-1, -2, -3]` it returns 4, but the falls add up to 6, so the answer is 7.

**Leaving out the starting point.** If `lowest` begins empty, it only sees totals after a number. The picture below runs that on `[1, 2]`.

<figure data-figure="start-skipped"></figure>

It returns 0, which is not a positive start.

### Cost

Each number takes one addition and one comparison, so this is O(n) time. Only `total` and `lowest` are kept, so it is O(1) space. The size of the answer no longer matters.
