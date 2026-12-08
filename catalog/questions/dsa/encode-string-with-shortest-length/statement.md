Given a string `s` of lowercase letters, write it using the pattern `k[encoded]`, which means `encoded` repeated exactly `k` times. Here `k` is a positive whole number written in digits. Patterns can be nested inside one another, and an encoding can mix plain letters with patterns, such as `3[qr]xyz`.

Find an encoding of `s` that is as short as possible, counted in characters. If no encoding is shorter than `s`, return `s` unchanged. If several encodings are equally short, return any one of them.

## Constraints
- `1 <= len(s) <= 100`
- `s` contains only lowercase English letters
