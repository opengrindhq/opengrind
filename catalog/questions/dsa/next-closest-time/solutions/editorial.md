## Walk forward minute by minute

A day has 1440 minutes. Start one minute after the given time and step forward. Each step builds the next time, wrapping from `23:59` back to `00:00`. The first time whose digits are all in the original set is the answer. The walk always stops by the time it reaches the given time again, because that time uses only its own digits. This takes at most 1440 steps: a fixed amount of work, so O(1) time and O(1) space.

## Try every arrangement of the digits

There are only four digits, so there are at most 4 × 4 × 4 × 4 = 256 ways to place them in the four slots. Take each arrangement as an hour (the first two slots) and a minute (the last two slots). Skip the ones that are not real times: an hour of 24 or more, or a minute of 60 or more. For each real time, measure how far it is after the given time, going forward and wrapping past midnight. A time equal to the given one counts as a full day away, so it is picked only when nothing else works. Keep the smallest distance.

Take `13:07`, with digits 1, 3, 0 and 7. The arrangement `13:10` is 3 minutes after `13:07`, and no earlier real time works. The minutes `08` and `09` are skipped because they need an 8 or a 9. The answer is `13:10`.

This is O(1) time, since at most 256 arrangements are checked, and O(1) space.
