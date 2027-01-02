## Count down from 23:59

Each `?` could be any digit, but not every mix of digits makes a real time. We want the latest mix that does.

Start with a search that needs no cleverness. Write down the real times from the latest, 23:59, one minute earlier each time. Compare each with the digits we were given. The first one that fits is the answer, because everything later was already tried.

The picture below runs this on `2?:?4`.

<figure data-figure="count-down"></figure>

A day has only 1,440 real times. The work never grows past that, so this is O(1) time and O(1) space. It is correct, and fast enough here.

It is still wasteful. For `00:0?` the loop tries 1,431 times before one fits. It spends nearly all of them on hours that the given digits rule out. We can work out each digit directly.

## Fill each hidden digit with its largest valid choice

Two times written as `hh:mm` compare like words. The first digit that differs decides which is later. So an earlier place always outweighs every later place.

That gives the rule. Go from left to right. At each `?`, write the largest digit that can still end up in a real time.

- **First hour digit:** 2, if the next digit is 0 to 3 or still hidden. Otherwise 1.
- **Second hour digit:** 3 after a 2. Otherwise 9.
- **First minute digit:** 5.
- **Second minute digit:** 9.

In the picture below, all four digits are hidden. Watch the crosses. They mark the digits that can't make a real time. The green digit is the largest one left.

<figure data-figure="all-hidden"></figure>

The first hour digit is the only place that must look ahead. In `?4:?3`, the next digit is already 4. An hour of 24 isn't real, so the 2 is out as well.

<figure data-figure="known-second"></figure>

### Why it is the latest

Look at any `?` on the way. A larger digit there can't be part of a real time. A smaller digit gives an earlier time, whatever comes after it. So the digit we write is the only right one. The next place then faces the same choice.

Taking the best choice at each place, and never going back, is called a greedy method. It is safe here because we check that a real time is still possible before we write the digit.

### The two slips

Writing 2 for every hidden first digit breaks on `?7:45`. It returns 27:45, which isn't a real time. The answer is 17:45.

The opposite slip is to forget that the next digit may be hidden too. If only 0 to 3 allow a 2, then `??:??` becomes 19:59. The `?` must allow it as well, since we can still turn it into a 3.

### Cost

There are at most four digits to fill, and each takes a fixed amount of work. That is O(1) time. We keep only the five characters, so it is O(1) space.
