A person types a message on an old phone keypad. Each key from `2` to `9` carries a few letters, in this order:

| Key | `2` | `3` | `4` | `5` | `6` | `7` | `8` | `9` |
|---|---|---|---|---|---|---|---|---|
| Letters | ABC | DEF | GHI | JKL | MNO | PQRS | TUV | WXYZ |

To type a letter, the person presses its key as many times as the letter's place on that key. One press of `3` gives D, two give E and three give F.

The phone sends only the keys that were pressed, in order, with no breaks between letters. So `22` could be B, or A typed twice.

<figure data-figure="question"></figure>

You are given `pressed_keys`, the string of keys the phone sent. Return how many different messages could have produced it. The count can be very large, so return it modulo `10^9 + 7`: the remainder after dividing by that number.

## Constraints

- `1 <= pressed_keys.length <= 10^5`
- Every character of `pressed_keys` is a digit from `2` to `9`.
