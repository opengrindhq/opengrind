## Try every cut from the front

Let `ways(i)` be the number of decodings of the suffix that starts at position `i`. The empty suffix has one decoding. If the digit at `i` is `0`, the suffix has none. Otherwise the digit can stand alone, which leaves `ways(i + 1)`, or it can pair with the next digit when the pair is between 10 and 26, which leaves `ways(i + 2)`. Add the two.

This is correct but repeats the same suffixes again and again. Its time grows exponentially with the length, so it is only a first step.

## One pass with two counts

Count from the front. Let `before` be the number of ways to decode the prefix two digits shorter than the current one, and `ways` the number for the prefix one digit shorter. For each new digit:

- If the digit is not `0`, it can stand alone, so add `ways`.
- If the last two digits form a number from 10 to 26, they can be one piece, so add `before`.

Then shift the two numbers along. Each digit is handled once: O(n) time, O(1) space. Checking the pair for 10 to 26 also rules out pairs that start with zero.

Walk through `s = "2020"`:

| Prefix | Last digit | Lone digit adds | Pair adds | Ways |
|---|---|---|---|---|
| `2` | 2 | | | 1 |
| `20` | 0 | nothing (0 alone) | 1 (`20`, from the empty prefix) | 1 |
| `202` | 2 | 1 (from `20`) | nothing (`02` is not a code) | 1 |
| `2020` | 0 | nothing (0 alone) | 1 (`20`, from the prefix `20`) | 1 |

The answer is 1, the cut 20 then 20.
