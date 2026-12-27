Each line of a log has a timestamp, a level and a message, in the form `<timestamp> <level>: <message>`. The timestamp has no spaces, and the level is a single word. Everything after the level's colon and space is the message. A message may contain spaces, colons or even the word `ERROR`.

Given `lines`, count the lines whose level is exactly `ERROR`, by message.

<figure data-figure="question"></figure>

- Lines with any other level are ignored, including `error` in small letters.
- Two messages are the same only if every character matches, letter case and spaces included.
- Return one string for each different ERROR message: its count, one space, then the message exactly as it appears in the line.
- List the strings in the order of their messages, comparing by character code. Capital letters come before small ones, so `Alpha` comes before `alpha`.
- If no line has the level `ERROR`, return an empty list.

## Constraints

- `1 <= lines.length <= 10^5`
- Each line is at most 200 characters long.
- Each message has at least one character.
- Messages use only characters from the Basic Multilingual Plane (no emoji), so character-code order is the same in every language.
