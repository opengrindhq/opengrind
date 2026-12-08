## Join both ways, then take the gcd of the lengths

Say a string `piece` builds both strings, so `str1` is `piece` repeated some number of times and so is `str2`. Then joining `str1 + str2` and `str2 + str1` gives the same text: both are the piece repeated enough times. So the test is simple. If the two joins match, a common piece exists. If they differ, none does.

When a common piece exists, the longest one has a length that divides both lengths. The longest such length is the greatest common divisor of the two lengths. The answer is the first that many characters of `str1`.

Take `str1 = "XYXYXY"` and `str2 = "XY"`:

| Step | Check | Result |
|---|---|---|
| 1 | Join both ways: `XYXYXYXY` and `XYXYXYXY` | Equal, so a common piece exists |
| 2 | Lengths 6 and 2: 6 mod 2 is 0, so the gcd is 2 | Length 2 |
| 3 | First 2 characters of `str1` | `XY` |

Joining and comparing takes time in the total length, and the gcd loop takes a few steps: O(n + m) time, with O(n + m) space for the joined strings. With lengths up to 1000, the gcd loop ends within a few steps.
