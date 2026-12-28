A chat has `number_of_users` users, numbered from 0. Everyone starts online.

You are given `events`, a log that is not always in time order. Each event is a list of three strings, and the times and user numbers in it are integers written as text:

- `["MESSAGE", time, mentions]` is a message sent at `time`. Its `mentions` text is `ALL`, `HERE`, or one or more `id<number>` tokens with single spaces between them.
- `["OFFLINE", time, id]` takes user `id` offline at `time`. They come back online by themselves at `time + 60`.

<figure data-figure="question"></figure>

A message counts like this:

- `ALL` counts once for every user, online or not.
- `HERE` counts once for every user who is online at that moment.
- Each `id<number>` token counts once for that user, online or not. A repeated token counts again.

When several things happen at the same time, users go offline and come back before any message is counted. So a user who comes back at the moment of a message is online for it.

Return a list where entry `i` is the number of times user `i` was mentioned.

## Constraints

- `1 <= number_of_users <= 100`
- `1 <= events.length <= 100`
- `1 <= time <= 10^5` for every event.
- A message has between 1 and 100 `id<number>` tokens, or is exactly `ALL` or `HERE`.
- Every `<number>` in a token is at least 0 and less than `number_of_users`.
- The user in an offline event is online just before it, or comes back at that same moment.
