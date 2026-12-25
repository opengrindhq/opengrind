## Find, remove and repeat

A digit's letter is not always right beside it. In `aa11`, the second `1` has another digit on its left. The letter it takes, the first `a`, stands three places back.

The leftmost digit is the easy one. Only letters stand before it, so the nearest is right beside it.

Cut out both and join the ends. What is left is a shorter string with one digit fewer, and the same rule works again. Repeat until no digit is left.

The picture below runs this on `ab1c2d`. Watch the grey cells: each round reads them again on the way to its digit.

<figure data-figure="first-digit-out"></figure>

This is correct, because it does just what the question says. But every round starts at the front again, over letters it has already read. Take 50 letters followed by 50 digits. The rounds read about 1,300 characters to clear a string of 100. That is O(n²) time, with O(n) space for the copy.

## Keep the standing letters

We don't need to search. The letters still standing are in order, so the nearest one to a digit is always the newest one.

So read the string once and keep the standing letters in a list:

1. A letter goes on the end.
2. A digit removes the letter at the end.

We add and remove only at one end, so the list is a stack. Its top is the newest standing letter.

The picture below reads the same string. Watch the top of the stack each time a digit arrives.

<figure data-figure="standing-letters"></figure>

At the end, the stack from the bottom up is the answer.

Now the hard case from the start, `aa11`. Watch the last arrow. It passes over everything already crossed out, and its letter is on top of the stack, waiting.

<figure data-figure="two-in-a-row"></figure>

### Why it is correct

After each character, the stack holds exactly the letters still standing, in their original order. A new letter is the furthest right, so it belongs on top. A digit's nearest standing letter is then the top one. When it goes, the letter below is nearest for the next digit.

The question promises that every digit has a letter to take. So the stack is never empty when a digit arrives. It can be empty afterwards, as in `aa11`, and then the answer is an empty string.

### The traps

Look on the correct side. The version below takes the letter after each digit and returns `ab`, but the answer is `ad`. The shorter string `ab1c` catches it too: it returns `ab`, not `ac`.

<figure data-figure="right-letter"></figure>

Dropping only the digits is wrong as well. On `aa11` that returns `aa`, but each digit should have taken an `a` with it.

### Cost

Each letter goes on the stack once and comes off at most once, and each digit does one removal. So this is O(n) time. With no digits, the stack holds every letter: O(n) space.

At 100 characters both versions are quick. The gain is that nothing is read twice, which matters once strings grow.
