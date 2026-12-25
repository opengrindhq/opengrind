## Assign pieces to letters by backtracking

The pattern doesn't say where one piece ends and the next begins. The first letter could stand for one character, or for half the string.

The simplest way is to cut `s` into one piece per pattern letter, in every possible way. Then check each cut: a repeated letter needs equal pieces, and different letters need different ones. For a pattern of 10 letters and a string of 20, that is 92,378 cuts. Many of them share the same bad start, and each is built in full before it is checked.

So check while cutting. If the first few pieces already break a rule, no cut that starts with them can work.

Go through the pattern from the left. At each letter there are two cases:

- **The letter has a piece.** There is nothing to choose. The string must continue with that same piece here.
- **The letter is new.** It could stand for any piece that starts here and that no other letter holds. Try them all, shortest first. Give the letter one, and go on to the rest of the pattern.

When the rest can't be matched, take the piece back and try the next one. Making a choice, following it, and undoing it at a dead end is called backtracking.

The picture below runs this on the pattern `aba` and the string `xxyyxx`. Watch the piece under `b`: it is taken back twice before one works. The search stops at the first mapping it finds, which need not be the neatest.

<figure data-figure="search"></figure>

### When the answer is no

One dead end proves nothing, because an earlier letter may hold the wrong piece. The answer is `false` only when the first letter has run out of pieces.

The picture below shows that on `xxx`. Watch `a` get a longer piece each time `b` runs out.

<figure data-figure="ruled-out"></figure>

### Why it's correct

Every mapping gives the first letter some piece that starts at 0, and all of those are tried. The same holds for each new letter after it. A piece is skipped only when another letter holds it, which the rules forbid. So no mapping is missed.

Three slips break it:

- **Checking one direction only.** A map from letter to piece can't tell that two letters share one. On `xxx`, that version gives `x` to both `a` and `b` and returns `true`. Keep a set of the pieces held as well.
- **Not undoing.** On `abba` and `dogcatcatdog`, a first try gives `b` the piece `o`. If `b` stays stuck on the last piece it tried, the later tries fail too, and the answer comes out `false`.
- **Stopping when the pattern ends.** The string must be used up too. On `aba` and `catcatcat`, `c`, `at`, `c` matches the first four characters and leaves the rest.

### Cost

Each call is reached by its own set of cuts in `s`. There are at most 2ⁿ sets of places to cut, where `n` is the length of `s`. Cutting and comparing a piece reads up to `n` characters. So the time is O(n · 2ⁿ).

The worst case is a pattern of all different letters, since no repeated letter cuts a branch short. With 20 of them on `abcdefghijklmnopqrss`, the search makes 917,504 calls before it says no.

The pieces held at one time don't overlap, so together they have at most `n` characters. The calls go at most `m` deep, where `m` is the length of the pattern. The space is O(n + m).
