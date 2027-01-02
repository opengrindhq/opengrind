## Try each digit

The unknown sits in the middle of the equation, inside `B`. But it is only one digit, so there are at most ten numbers `B` could be.

That is few enough to check them all. First split the string into `A`, `B` and `C`. Then put a digit in place of `x` and ask whether the equation is true.

Multiply to check it, rather than divide. `A / B = C` is exact only when `B × C = A`. The picture below tries the digits on the first example. Watch the bottom row: the right digit is the one that gives 96.

<figure data-figure="try-digits"></figure>

Start at 0, not 1. Zero can't be the first digit of `B`, but it can be the last. For `40 / 4x = 1` the answer is 0, and code that starts at 1 never finds it.

The picture below shows the other place for `x`. Here 0 would be the first digit, so it is skipped.

<figure data-figure="x-first"></figure>

### Why multiplying is safer

In many languages, dividing two integers drops the remainder. Take `18 / 1x = 1`. The first digit tried is 0, and `18 / 10` comes out as 1 with 8 thrown away. That looks like a match, so the code returns 0. The answer is 8.

Multiplying has no remainder to lose: `10 × 1` is 10, which is not 18.

### Cost

There are never more than ten digits to try, and each takes a few steps. The string is never longer than 12 characters. So this is O(1) time and O(1) space.

## Work out B

Ten tries are cheap, but we can do it with none. We know both `A` and `C`, and `B × C = A`. So `B` must be `A / C`.

The equation is promised to be true for one digit. So this division leaves no remainder, and its answer is the full `B`, hidden digit included.

All that is left is to read the right digit. Write the worked-out `B` under the `B` with the `x`. The digit under `x` is the answer. The picture below does this on the first example.

<figure data-figure="work-out"></figure>

### Why it's correct

`C` is at least 1, so only one number times `C` gives `A`. That number is the `B` we want. Its other digit agrees with the one we were given, because the equation has an answer.

Don't always take the last digit. In `84 / x1 = 4`, `B` is 21 and `x` comes first, so the answer is 2. Reading the last digit would return 1.

This method leans on the promise. If some equations had no answer, we would have to check the remainder and the known digit too.

### Cost

One division and a look at two characters: O(1) time and O(1) space. Both approaches are constant, so either is a fine answer. This one does less work. Trying the digits stays easy to adapt when the equation has another form.
