You are given a log of actions on a website. Each entry `[id, minute]` says that the user with that `id` acted during that minute. One user can act many times in the same minute, and many users can act in the same minute.

A user's active minutes are the number of different minutes in which that user acted. Several actions in one minute count only once.

Return a list `answer` of length `k`. Its first item counts the users with exactly 1 active minute, its second item counts the users with exactly 2, and so on up to `k`.

## Constraints

- `1 <= logs.length <= 10^4`
- `0 <= id <= 10^9`
- `1 <= minute <= 10^5`
- `k` is at least the largest active-minute count of any user, and at most `10^5`.
