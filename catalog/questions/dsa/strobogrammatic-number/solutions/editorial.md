## Build the turned number

Turning a number upside down moves every digit and changes some of them. That is hard to picture in your head, so start by writing the result down.

A half turn does two things at once:

- It reverses the order. The last digit comes first.
- It turns each digit. `0`, `1` and `8` read the same, `6` becomes `9`, and `9` becomes `6`.

So read `num` from its last digit to its first, turn each digit, and write it down. If a digit can't be turned, such as `2`, return `false` at once. At the end, compare what you wrote with `num`.

The picture below does this for the first example, `9618196`. Watch the purple boxes: the digit just read lands at the opposite end.

<figure data-figure="write-it-out"></figure>

This is correct, because it does exactly what the question describes. It reads each digit once, so it takes O(n) time. The turned number is as long as `num`, so it needs O(n) space.

That copy is the only waste. We write each digit down, and look at it once more to compare it.

## Pair digits from both ends

We already know where each digit lands: in the opposite place. So we also know which digit it will be compared with. The first digit must turn into the last one, the second into the second to last, and so on.

That means we can compare right away and write nothing. Put `lo` on the first digit and `hi` on the last. Turn the digit at `lo`, and check that it equals the digit at `hi`. Then move both inward. Walking in from both ends like this is called two pointers.

The picture below runs it on the same number. Watch the green places grow from both ends.

<figure data-figure="pair-ends"></figure>

### Why it's correct

Every digit lands in one known place, so the number reads the same exactly when every place agrees. One check covers both places of a pair. If `9` turns into `6`, then `6` turns back into `9`.

A digit that can't be turned has no partner. It never equals the digit at `hi`, so the same check rejects it.

### Two traps

**A palindrome check is not enough.** A palindrome reads the same from right to left. `1661` does, but each `6` becomes a `9`, so the turned number reads `1991`.

<figure data-figure="inner-pair-fails"></figure>

**The middle digit needs a check too.** With an odd number of digits, one digit is in no pair. It stays in its place, so it must be `0`, `1` or `8`. Looping while `lo < hi` never looks at it. The picture below shows that version on `16291`.

<figure data-figure="middle-skipped"></figure>

Looping while `lo <= hi` fixes this. When `lo` and `hi` meet, the same check compares the middle digit with itself.

### Cost

Each step settles two digits, so there are about `n / 2` steps, and each does a fixed amount of work. That is O(n) time. We keep two positions and a list of five digit turns, which never grows, so it is O(1) space.
