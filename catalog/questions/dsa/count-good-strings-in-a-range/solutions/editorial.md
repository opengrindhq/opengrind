## Check every string in the range

Checking one string is easy. The trouble is how many there are between the two bounds.

The direct way is to walk from `s1` to `s2` in alphabetical order. Look for `evil` in each string, and count those without it. The picture below does this on the fourth example, where the range is tiny.

<figure data-figure="every-string"></figure>

It is correct, since no string is skipped. But with `n = 500` the range can hold up to 26^500 strings. For `r` strings in the range it takes O(r · n · m) time, where `m` is the length of `evil`. It holds one string at a time, so O(n) space. We need to count strings without building them.

## Count by the matched length of the avoided piece, walking both bounds

### One bound at a time

Two bounds at once are awkward. So count the good strings up to `s2`, then those up to `s1`, and subtract. That also takes away `s1` itself, so add 1 back if `s1` is good.

<figure data-figure="two-counts"></figure>

### What to remember about a string

Two strings of the same length have the same future if their ends match the same amount of `evil`. Here "match" means the longest start of `evil` that is also the end of the string. We call its length the matched length. The letters before it can never matter again.

So we never list strings. We keep one count for each matched length, from 0 to `m - 1`. A string that reaches `m` holds `evil` and is dropped.

### What one more letter does

The next letter of `evil` makes the match one longer. Any other letter breaks it, but maybe not fully. After `aa`, one more `a` still leaves `aa` at the end.

To handle that, we need to know where `evil` overlaps itself. For each start of the piece, the picture below finds the longest shorter start that also ends it. When a letter doesn't continue the overlap, try the next shorter one, which is already written.

<figure data-figure="overlaps"></figure>

Now fill in the moves. When a letter breaks the match, the longest overlap is what remains. So the letter does exactly what it does in that earlier row, which is already filled. Watch each row copy from the row tinted blue.

<figure data-figure="moves"></figure>

This way of falling back is the KMP algorithm. The finished grid of moves is called an automaton.

### Walk along the bound

Read the bound one letter at a time. Every good string that is still possible is in one of two groups:

- **Already below the bound.** An earlier letter was smaller, so any letter may come next. The moves say where each one leads.
- **Equal to the bound so far.** That is a single string, the bound's own start. A smaller letter puts it in the first group. The bound's own letter keeps it here.

The picture below walks `aabab` and then `aaazy`, avoiding `aab`. Watch the last column: it is what was carried on, plus what just went below.

<figure data-figure="walk"></figure>

The first walk counts 649 strings and the second 648, yet only three numbers are kept at each letter. Counting along a bound like this is known as digit DP.

### Why nothing is missed or counted twice

A string below the bound first differs from it at exactly one letter. It joins the counts at that letter and only there. After that, each letter moves it to exactly one matched length, or drops it when `evil` appears.

Falling back to 0 on every broken match looks simpler, but it misses pieces. In example 3, `aab` contains `ab`. Going back to 0 at the second `a` hides that, and the count comes out as 26 in place of 25.

The bound's own start can hold `evil` too. From then on nothing new may leave it, so the walk stops adding strings there.

Every count is kept modulo `10^9 + 7`. The subtraction can then go below zero, so add the modulus back in C++, Java and JavaScript.

### Cost

Each walk reads `n` letters. At each one it goes through `m` matched lengths and at most 26 moves from each. That is O(n · m · 26) time, for two walks. The moves take O(m · 26) space, and the counts O(m).
