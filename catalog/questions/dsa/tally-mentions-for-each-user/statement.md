There are `number_of_users` users, numbered from 0. Every user starts online.

The `events` list holds two kinds of events, and they are not necessarily sorted by time. Each `time` is a whole number written as a string, and so is the user number in an offline event. Each event is a list of three strings:

- A message event `["MESSAGE", time, mentions]` happens at `time`. The mention string is `ALL`, `HERE`, or one or more `id<number>` tokens separated by single spaces.
- An offline event `["OFFLINE", time, id]` takes user `id` offline at `time`. The user comes back online 60 time units later, at `time + 60`.

Here is how a message counts:

- `ALL` counts once for every user, whether or not they are online.
- `HERE` counts once for every user who is online at that time.
- Each `id<number>` token counts once for that user, even if the user is offline. Repeated tokens count again.

A status change at a time is applied before any message at the same time. A user who comes back online at the moment a message arrives is online for that message.

Return a list where entry `i` is the number of mentions user `i` received across all message events.

## Constraints

- `1 <= number_of_users <= 100`
- `1 <= events.length <= 100`
- Each event has exactly three strings. The first is `MESSAGE` or `OFFLINE`.
- `1 <= time <= 10^5` for every event.
- A message names between 1 and 100 `id<number>` tokens, or is `ALL` or `HERE`.
- Every `<number>` in an `id<number>` token is at least 0 and less than `number_of_users`.
- The user in an offline event is online at the moment that event happens.
