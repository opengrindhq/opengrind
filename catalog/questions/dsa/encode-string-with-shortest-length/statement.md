You are given a string `s` of lowercase letters. Write it in as few characters as you can.

You may write `k[part]`, which means `part` repeated exactly `k` times. Here `k` is a positive whole number, written in digits. Plain letters and repeats can be mixed, as in `3[qr]xyz`. A repeat can also sit inside another, as in `2[5[a]b]`.

Every character counts, including digits and brackets. Return the shortest way to write `s`. If nothing is shorter than `s` itself, return `s` unchanged. If several answers are equally short, return any of them.

<figure data-figure="question"></figure>

## Constraints
- `1 <= len(s) <= 100`
- `s` contains only lowercase English letters
