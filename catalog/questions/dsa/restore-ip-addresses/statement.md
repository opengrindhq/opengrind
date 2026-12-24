A network address has four parts with dots between them, such as `192.168.0.1`. Each part is a number from 0 to 255, written with no extra zeros in front. So `0` is allowed as a part, but `01` and `00` are not.

You are given a string `s` of digits. Place three dots into it to make an address. Keep every digit, in the same order.

Return every address that can be made this way, in any order. If there is none, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 20`
- `s` contains only the digits `0` to `9`
