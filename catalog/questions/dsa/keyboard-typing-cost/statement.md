A keyboard is one row of 26 keys, numbered from 0 at the left end to 25 at the right end. Each key holds a different lowercase letter, and the letters are in a jumbled order.

A finger starts on position 0. To type a letter, the finger slides to the position of that letter. Sliding from position i to position j costs |j - i|.

Given the keyboard layout and a message, return the total cost of typing the message from left to right, starting from position 0.

## Constraints

- `keyboard` holds each lowercase letter exactly once.
- `1 <= message.length <= 100000`
- `message` holds only lowercase letters.
