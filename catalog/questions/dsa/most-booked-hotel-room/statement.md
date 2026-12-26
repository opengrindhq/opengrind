You are given the log of a hotel as a list of strings, `events`, in the order they happened. Each event is a sign followed by a room id:

- `+` is a **booking**: that room was booked.
- `-` is a **release**: that room was freed.

A room id is one digit from `0` to `9`, then one letter from `A` to `Z`, such as `5C`.

<figure data-figure="question"></figure>

Every room starts free. The log is always valid: a room is booked only while it is free, and released only while it is booked. Some rooms may still be booked when the log ends.

Return the id of the room that was booked the most times. If rooms tie, return the id that comes first in dictionary order. The digit is compared first, then the letter.

## Constraints

- `1 <= events.length <= 10^5`
- Each event is `+` or `-`, then a digit `0` to `9`, then a letter `A` to `Z`.
- The log is valid, as described above.
