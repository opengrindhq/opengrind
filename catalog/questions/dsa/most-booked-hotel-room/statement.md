You are given a log of room events for a hotel. Each event is a string. A string starting with '+' means that room was booked. A string starting with '-' means that room was freed. After the sign comes the room id: one digit from 0 to 9, then one uppercase letter from A to Z.

The log is always valid. A room is only booked while it is free, and only freed while it is booked. Every room starts free.

Return the id of the room that was booked the most times. If two or more rooms share the most bookings, return the id that comes first in dictionary order.

## Constraints

- `1 <= events.length <= 10^5`
- Each event is `+` or `-` followed by a room id: a digit `0` to `9`, then a letter `A` to `Z`.
- The log is valid, as described above.
