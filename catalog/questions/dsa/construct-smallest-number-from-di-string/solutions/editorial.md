## Try digits in order and backtrack

A `D` is the hard part. A digit with a `D` after it needs a smaller digit next, so taking the smallest digit at once can leave nothing to follow it.

The plain way is to try. Fill the string from left to right. At each position, place the smallest unused digit that fits the letter before it. When nothing fits, that is a dead end. Take the last digit back and try the next one.

The digits 1 to n + 1 are enough. Take any string that follows the pattern. Replace its smallest digit by 1, the next by 2, and so on. Every comparison stays the same, and no digit gets bigger.

The picture below fills the pattern `DDI`. Watch 1 and 2 fail in front before 3 works.

<figure data-figure="search"></figure>

Digits are tried from the smallest up, so the first full string is the smallest one.

The dead ends are what cost time. Each extra `D` in a run can double the number of tries. Eight `D`s take 512 calls, and each call looks at up to nine digits. That is O(n × 2^n) time in the worst case, and O(n) space for the digits placed. It is fast enough for eight letters.

## Hold digits until the pattern rises

Every dead end above has the same cause: a digit was written before the smaller digits that must follow it were set aside.

So don't write a digit while its letter is `D`. Take the digits 1, 2, 3 and so on, and put each one on a pile. When the letter is `I`, or the pattern has ended, empty the pile from the top. The digits went on rising, so they come off falling, which is what a run of `D`s asks for.

The picture below builds the same string for `DDI`, and never takes a digit back.

<figure data-figure="pile"></figure>

A pile where you add and take only at the top is called a stack.

### Why it is the smallest

Two strings of the same length are decided at the first position where they differ. So each position, from the left, should hold the smallest digit it can.

A position followed by two `D`s needs two smaller unused digits after it. The smallest digit with two unused ones below it is the third unused one. That is exactly the digit on top when the pile is emptied. The picture shows this on the third example. Watch positions 1 to 3.

<figure data-figure="runs"></figure>

Each time the pile is emptied, the used digits are the smallest ones. Every digit still to come is larger, so the `I` holds without a check.

### Two slips

Emptying the pile only at an `I` loses the last run. The test `IID` catches it:

<figure data-figure="lost-end"></figure>

Swapping two neighbours at each `D` works for a single `D`, but not for two in a row. The test `DDI` catches it:

<figure data-figure="one-swap"></figure>

### Cost

Each digit goes on the pile once and comes off once, so the time is O(n). The pile and the string need O(n) space. With at most nine digits, both approaches are quick. What this one saves is every dead end.
