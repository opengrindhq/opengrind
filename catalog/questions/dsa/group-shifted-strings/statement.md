Shifting a string means moving every letter forward or backward in the alphabet by the same amount. Letters wrap around: moving forward past `z` lands on `a`, and moving backward past `a` lands on `z`. A shift keeps the length of the string, so strings of different lengths never belong together.

Two strings belong together when one of them is a shift of the other. Given `strings`, group them so that every group holds strings that belong together. Each string goes in exactly one group.

Return the groups in any order, and the strings inside each group in any order.

## Constraints

- `1 <= strings.length <= 200`
- `1 <= strings[i].length <= 50`
- `strings[i]` consists of only lowercase English letters
