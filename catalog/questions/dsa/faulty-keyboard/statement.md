A keyboard works normally for every key except `i`. Each time the faulty `i` key is pressed, the text already on the screen is reversed, and no letter is added. Every other key adds its letter to the end of the text as usual.

You are given a string `s`. Type its characters one at a time, from the first to the last, starting with an empty screen. Return the text left on the screen.

The picture shows the keys of the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase English letters.
- `s[0]` is not `i`.
