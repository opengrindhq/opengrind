## Mark covered characters

First find where every word occurs. For each word, try every starting position in the string, and where the word matches, record that the characters from there on are covered. Doing this with a difference count is tidy: add one where an occurrence starts, and take one away just past where it ends. A running total then tells you, for each character, how many occurrences cover it. A character is bold when that total is above zero.

Finally, write the string out. Open a tag where a run of bold characters starts, and close it where the run ends. Two parts that overlap or touch are one run, so they get one pair of tags automatically.

On the first example, `s = "xaby"` and `words = ["ab", "by"]`:

| Position | Character | Occurrences starting or ending here | Running count | Bold? |
|---|---|---|---|---|
| 0 | `x` | none | 0 | no |
| 1 | `a` | `ab` starts | 1 | yes |
| 2 | `b` | `by` starts | 2 | yes |
| 3 | `y` | `ab` ends (before this) | 1 | yes |

The bold run is positions 1 to 3, so the answer is `x<b>aby</b>`.

Each word is checked at up to 1000 positions, and each check costs at most 10 letters. That is O(n * W * L) time for n characters, W words and length L, and O(n) space. At the given limits this is fast.
