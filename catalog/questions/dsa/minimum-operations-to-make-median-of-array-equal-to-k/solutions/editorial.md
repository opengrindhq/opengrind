## Sort, then move only the side of the median that is on the wrong side of k

The median is one value, so it looks as if one value has to change. But when that value moves, it may stop being the median.

Sort the array first, and count places from 0. With `n` values, the median sits at place `m = n / 2`, rounded down. For an even length, that is the larger of the two middle values.

The picture below uses the fourth example, `[9, 5, 2, 8, 6, 9]` with `k = 4`. Watch what happens when we lower only the middle value and sort again.

<figure data-figure="middle-alone"></figure>

The values below the middle got in the way. In sorted order, everything before the middle is no larger than the middle. So if place `m` is to hold `k`, places 0 to `m` must all hold `k` or less.

That tells us exactly what to pay for when the median is above `k`:

- **Places 0 to `m`.** A value above `k` comes down to `k`, which costs `value - k`. A value that is already `k` or less stays, and costs nothing.
- **Places after `m`.** They hold at least as much as the old median, so they are above `k` already. They stay too.

The picture below runs this on the same example. Every orange block is one operation. Watch the green tops: no checked stack is left above 4.

<figure data-figure="come-down"></figure>

When the median is below `k`, the same argument is turned around. Places `m` to the end must hold `k` or more. Each lower value there goes up to `k`, and the places before the middle stay. The picture below shows it on the second example.

<figure data-figure="go-up"></figure>

If the median already equals `k`, every place on the chosen side is already right, so the loop adds up to 0.

### Why nothing cheaper works

Take the case where the median is above `k`. At the end, at least `m + 1` values must be `k` or less, whichever ones they are. Bringing a value down to `k` costs more the larger it is. So the `m + 1` smallest values are the cheapest ones to use, and those are places 0 to `m`. Each one pays only its distance to `k`, and no less would do.

Two slips are easy to make:

- Paying only for the median. On `[5, 5, 5]` with `k = 1`, that gives 4, but the answer is 8. The 5 before the middle has to come down too.
- Paying for every value above `k`. On `[7, 1, 4, 9]` with `k = 5`, that also lowers the 9 and gives 6. The answer is 2.

### Cost

Sorting takes O(n log n) time. The loop after it visits each place at most once, which is O(n), so the sort decides the total. The sorted copy takes O(n) space.

The total can be far larger than any one value. With 200,000 values of up to 10^9 it passes what 32 bits can hold, so keep it in a 64-bit integer.
