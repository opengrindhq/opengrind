A keyboard is one row of 26 keys, numbered from 0 at the left end to 25 at the right end. Each key holds a different lowercase letter, and the letters can be in any order.

One finger starts on position 0. To type a letter, it slides to the key that holds that letter. A slide from position `i` to position `j` costs `|j - i|`, so typing the letter the finger is already on costs 0.

Given `keyboard` and `message`, return the total cost of typing the message from left to right.

<figure data-figure="question"></figure>

## Constraints

- `keyboard` has exactly 26 characters, each lowercase letter once.
- `1 <= message.length <= 100000`
- `message` holds only lowercase letters.
