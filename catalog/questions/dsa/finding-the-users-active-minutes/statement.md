You are given `logs`, a list of actions on a website. Each entry `[id, minute]` says that the user with that `id` acted during that minute. The entries are in no particular order. One user can act several times in the same minute, and different users can act in the same minute.

A user's **active minutes** are the number of different minutes in which that user acted. Several actions by one user in one minute count once.

<figure data-figure="question"></figure>

You are also given an integer `k`. Return a list `answer` of length `k`. Its first item is the number of users with exactly 1 active minute, its second item the number with exactly 2, and so on up to exactly `k`.

## Constraints

- `1 <= logs.length <= 10^4`
- `0 <= id <= 10^9`
- `1 <= minute <= 10^5`
- `k` is at least the largest number of active minutes of any user, and at most `10^5`.
