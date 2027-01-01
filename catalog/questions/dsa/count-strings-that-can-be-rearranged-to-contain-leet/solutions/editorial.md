## Carry twelve counts from letter to letter

There are 26^n strings, far too many to check one by one. But order doesn't matter here, because we may rearrange. A string counts when it holds at least one `l`, at least two `e`'s and at least one `t`. Put those four letters side by side as `leet`, and the rest can go anywhere.

So for each string we only need to know three things:

- **Is there an `l`?** Yes or no.
- **Is there a `t`?** Yes or no.
- **How many `e`'s?** None, one, or two or more. A third `e` changes nothing.

That makes 2 × 2 × 3 = 12 groups. We keep one count for each group and never build a string. Adding a letter moves a whole group at once. An `e` moves it one line down, and a missing `l` or `t` moves it to the right. Any of the other 23 letters leaves it where it is. So does a letter the group already has enough of.

The picture below adds four letters. Watch the green box, and where its sum comes from.

<figure data-figure="twelve-counts"></figure>

The last box ends at 12: the 12 orders of `l`, `e`, `e` and `t`. From the next letter on, the strings in that box stay there, whichever of the 26 letters is added.

Every string has one last letter, so it is counted once. Working out each length from the one before is called dynamic programming.

Each letter moves 12 counts, so the time is O(n) and the space is O(1). That is fast enough. But the strings that fail are simple enough to count with no loop over the letters at all.

## Count the failing strings with inclusion-exclusion

Counting strings with *enough* of each letter is awkward. Counting strings with *too few* is easy. A string with no `l` is any string over the other 25 letters, so there are 25^n of them.

So count the strings that fail, and take them away from all 26^n. A string fails when it breaks at least one of three rules: it has no `l`, it has no `t`, or it has fewer than two `e`'s.

### Too few e's

This rule breaks in two ways: no `e`, or exactly one. With no `e`, every place has 25 choices. With one `e`, pick its place in `n` ways, then fill the others in 25^(n-1) ways. Together that is 25^n + n × 25^(n-1).

If `l` or `t` is missing too, the same sum works with fewer letters. The picture below shows all three sizes for `n = 4`.

<figure data-figure="few-e"></figure>

### Taking each failing string away once

The three rules overlap. `team` has no `l` and only one `e`. If we take away the strings for each rule, `team` goes twice. So we give back the strings that break two rules, then check the ones that break all three.

Follow the four words in the picture below. Each failing word must end at exactly 1, and `leet` must stay at 0.

<figure data-figure="once-each"></figure>

Adding the single counts, subtracting the pairs and adding the triple is called inclusion-exclusion.

### Why it is correct

Look at how often a failing string is counted:

- It breaks one rule: once.
- It breaks two: 2 − 1 = 1.
- It breaks all three: 3 − 3 + 1 = 1.

A string that breaks no rule is in none of the counts, so it is never taken away.

Three slips break it:

- **Forgetting the strings with exactly one `e`.** That asks for only one `e`, and at `n = 3` it gives 6 instead of 0. Those are the orders of `l`, `e` and `t`.
- **Leaving out the triple.** At `n = 2` it gives 575 instead of 0.
- **A negative remainder.** We subtract numbers already reduced modulo 10^9 + 7. In C++, Java and JavaScript the result can be below zero. At `n = 9` that gives -52386767. Add the modulus before the last `%`.

### Cost

There are a fixed number of powers. Each takes O(log n) multiplications by repeated squaring. So the time is O(log n) and the space is O(1).
