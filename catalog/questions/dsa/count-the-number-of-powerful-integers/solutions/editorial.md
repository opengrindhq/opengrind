## Check every number in the range

Testing one number is easy. The trouble is that the range can hold 10¹⁵ of them.

The simplest way is to go from `start` to `finish` and test each one. Count it when its text ends in `s` and no digit is above `limit`. This is correct, but it takes O(finish − start) time. In the first example it tests 1,301 numbers to find 9.

Most of that work is wasted, because only one number in every hundred ends in `35`. The picture below keeps those and throws the rest away.

<figure data-figure="leading-parts"></figure>

## Fix the ending, then walk the largest leading part

A powerful number is a **leading part** followed by `s`. The ending never changes, so we count leading parts and never list a number.

First, count up to `finish`. With the same ending, a larger leading part makes a larger number. So one division gives the largest leading part that still fits. If even `s` alone is too large, none fits and the count is 0.

Now count the leading parts from 0 up to that one, using only digits from 0 to `limit`. Walk its digits from the left. At each place, look at the allowed digits:

- **Smaller digits** keep the leading part below the largest one, whatever follows. Every later place is free, so it has `limit + 1` choices. With `k` places left, each smaller digit gives `(limit + 1)ᵏ` leading parts.
- **The same digit**, if it is allowed, leaves the question open. Move to the next place.
- **A larger digit** goes past the largest leading part, so it adds nothing.

If every place matched, add 1 for the largest leading part itself. The picture runs this on the first example. Watch a whole row turn blue in one step.

<figure data-figure="walk"></figure>

The last steps handle the lower end. Numbers below `start` were counted too, so count up to `start − 1` the same way and subtract.

### When a digit is above the limit

A digit above `limit` can turn up at any place. Every allowed digit is smaller there, so add all of them and stop. No allowed leading part can match past that place.

<figure data-figure="stop"></figure>

This is also why checking only the ending fails. From 1 to 1000 with limit 1 and ending `1`, it returns 100, and the answer is 4.

### Why nothing is missed

Any leading part below the largest one has one first place where they differ, and its digit there is smaller. It is counted at that place and no other. A leading 0 changes nothing, so shorter leading parts are in the count as well.

This way of counting is called digit DP. Here the only thing to remember is whether the digits so far still match the largest leading part.

### Cost

`finish` has at most 16 digits. Each of the two counts visits at most that many places, and works out one power at each. Taking a power as one step, that is O(log finish) time, however wide the range is. Holding the digits takes O(log finish) space.
