## Count the @ and check the positions

An address can hold several dots, and only some of them count. A check that just looks for a dot is easy to write and easy to get wrong.

A direct way is to split the address at its `@`, look for a dot in the second part, then split that part again to measure its ending. It works, but it builds new strings only to ask where things are.

Every rule is about where two characters stand: the only `@` and the final dot. Once we have those two positions, no rule needs a search of its own.

1. Count the `@` signs. There must be exactly one. This comes first, because the other rules talk about "the `@`".
2. Find the `@`. It must not be at position 0 or at the last position.
3. Find the final dot. It must be past the `@`.
4. Work out how many characters follow that dot: `after = n - dot - 1`, where `n` is the length. There must be at least two.

The picture below does this for `a.b@c.io`, which has a dot on each side of the `@`. Watch the brace: it shows the part of the address each rule is about.

<figure data-figure="every-rule"></figure>

### The dot that doesn't count

It is tempting to ask only whether the address has a dot. The picture below runs that check on `a.b@cdef`, and it gives the wrong answer.

<figure data-figure="dot-ignored"></figure>

The dot is real, but it is in the name, before the `@`. The right check compares the two positions.

<figure data-figure="dot-too-early"></figure>

### Why the final dot is enough

The final dot is further right than every other dot. If it is before the `@`, so are all the others, and the part after the `@` has none. If it is past the `@`, that part has a dot, and one is all the rule asks for.

With no dot at all, the search returns -1. That is less than any position of the `@`, so the same comparison rejects the address.

The first dot would not do. In `a.b@c.io` it is in the name, so a check that uses it rejects a good address.

Take care with the count at the end. In `x@y.z` the dot is at position 3 and the length is 5, so `5 - 3 - 1 = 1` character follows it. Leave out the `- 1` and you count the dot too, and accept a bad address.

### Cost

Counting the `@` reads the whole string once. Finding the `@` and the final dot reads it at most once each. For `n` characters that is O(n) time. We keep four numbers and build no new string, so it is O(1) space.
