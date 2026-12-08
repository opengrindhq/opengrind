A party has `n` friends, numbered from `0` to `n - 1`. The room has infinitely many chairs, numbered `0, 1, 2`, and so on.

Each friend arrives once and leaves once. When a friend arrives, they take the empty chair with the smallest number. When a friend leaves, their chair becomes empty from that moment on. If another friend arrives at that same moment, that friend may take the chair.

You are given `times`, where `times[i] = [arrival, leave]` gives the arrival time and the leaving time of friend `i`. All arrival times are different. You are also given `target_friend`, the number of one friend.

Return the number of the chair that friend `target_friend` sits on.

## Constraints

- `2 <= n <= 10^4`, where `n = times.length`
- `times[i]` has exactly two integers, with `1 <= arrival < leave <= 10^5`
- All arrival times are different
- `0 <= target_friend <= n - 1`
