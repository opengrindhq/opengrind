You are given a list of integers `arr`. Some values may appear more than once.

Count two things:

- `odd`: how many different values appear an odd number of times.
- `even`: how many different values appear an even number of times.

Return them as a list `[odd, even]`. Each value counts once, however many times it appears. An empty list gives `[0, 0]`.

<figure data-figure="question"></figure>

What matters is how often a value appears, not the value itself. In this list, 7 is an odd number, but it appears twice, so it adds one to `even`.

## Constraints

- `0 <= arr.length <= 5000`
- `1 <= arr[i] <= 10^9`
