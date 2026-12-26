A party has `n` friends, numbered `0` to `n - 1`. The room has chairs numbered `0, 1, 2`, and so on, and never runs out of them.

You are given `times`, where `times[i] = [arrival, leave]` says when friend `i` arrives and when they leave. No two friends arrive at the same time. The list is not always in order of arrival.

An arriving friend takes the empty chair with the smallest number and keeps it until they leave. The chair is empty again from that moment on. A friend who arrives at exactly that moment may take it.

<figure data-figure="question"></figure>

Return the number of the chair that friend `target_friend` sits on.

## Constraints

- `2 <= n <= 10^4`, where `n = times.length`
- `times[i]` has exactly two integers, with `1 <= arrival < leave <= 10^5`
- All arrival times are different
- `0 <= target_friend <= n - 1`
