## Test each run of k digits

Write `num` out as its digits. There are `d` digits, so there are `d - k + 1` runs of `k` digits that sit side by side. Take each run in turn, read it as a number, and check two things: the number is not zero, and it divides `num` with nothing left over. Count the runs that pass.

Zero is skipped before the divide, because `num % 0` has no answer. A run that starts with 0 is still a number: `05` is `5`, so it counts when it divides `num`.

`num` has at most ten digits, so every run is a small number and each test is a single division. The work is `d - k + 1` runs, each of `k` digits to read, so the time is O(d × k). With at most ten digits that is at most 30 digit reads. The space is the digit string, O(d).

Take `num = 1212` with `k = 2`. The runs are `12`, `21` and `12`. The first `12` divides `1212` (it is 101 times `12`). `21` does not divide it. The last `12` divides it again. The count is 2.
