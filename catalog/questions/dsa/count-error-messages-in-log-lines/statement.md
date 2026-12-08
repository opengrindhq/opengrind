Each line of a log has a timestamp, a level and a message. The timestamp is one word with no spaces. Then comes the level, a single word, followed by a colon and a space. The rest of the line is the message, and it may contain spaces, colons or even the word `ERROR`.

Given `lines`, look only at the lines whose level is exactly `ERROR`, and count them by message. Lines with other levels, including `error` in lowercase, are ignored. Messages are compared exactly, letter case and spaces included.

Return one string for each distinct ERROR message, in the form `<count> <message>`: the count, one space, then the message exactly as it appears in the line. List the strings in the order of their messages, comparing by character code, so `Alpha` comes before `beta`. If no line is an ERROR line, return an empty list.

## Constraints

- `1 <= lines.length <= 10^5`
- Each line has the form `<timestamp> <level>: <message>`, with a timestamp that has no spaces and a message of at least one character
- Each line is at most 200 characters long
- Messages use only characters from the Basic Multilingual Plane (no emoji), so character-code order is the same in every language
- Each count is at most 10^5
