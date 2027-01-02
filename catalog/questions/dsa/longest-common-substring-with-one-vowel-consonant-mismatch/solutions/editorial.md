## Try every start pair

A match can start anywhere in `s` and anywhere in `t`. We don't know which two starts give the longest one.

So try every pair of starts. From each pair, walk right through both strings together. Equal letters join the match. The first mismatch may join too, if both letters are vowels or both are consonants.

Two things stop the walk before a string ends. One is a vowel against a consonant, which no match may hold. The other is a second mismatch. The pair that stops the walk is not counted.

The picture below runs this on `s = "abb"` and `t = "aebc"`. Each step fills one cell of the grid, for one pair of starts. Watch the last `b` of `s` and the `c`: that pair is compared from three different starts.

<figure data-figure="every-start"></figure>

It is correct, because every match starts at one of these pairs. But two strings of 1,000 equal letters take over 300 million comparisons. That is O(n × m × min(n, m)) time and O(1) space, where `n` and `m` are the lengths of the strings.

## Slide along each diagonal

The repeated work has a pattern. If we move one letter forward in both strings, we compare the same pairs again, minus the first. Those starts all belong to one way of lining the strings up.

So fix the line-up first. Now each letter of `s` faces at most one letter of `t`, and a match is a stretch of neighbouring pairs. We want the longest stretch with no vowel against a consonant, and at most one mismatch.

One walk from left to right finds it. At each pair, keep the longest match that ends there. An equal pair makes it one longer. The interesting moment is a second mismatch, and the picture below stops there.

<figure data-figure="second-mismatch"></figure>

**Only the older mismatch has to go.** Any match that reaches the new one and still holds the old one has two. So the match now starts just past the old one, and every letter in between is kept.

A vowel against a consonant is stricter. Nothing that holds that pair is allowed, so the match empties and starts again after it.

This moving stretch is called a sliding window. The code keeps its start in `left`, and the position of its one mismatch in `soft`.

Now do this for every line-up. In a grid with a row for each letter of `s` and a column for each letter of `t`, a line-up is a diagonal. The picture below walks them all, on the same strings as before. Watch the numbers grow down a line-up, and drop to 0 at a red pair.

<figure data-figure="every-line"></figure>

### Why nothing is missed

Every match lies on one diagonal and ends at one pair. At that pair, the window is the longest allowed match ending there. The start only moves past letters that no later match on that diagonal could hold. So the largest window seen is the answer.

Restarting at the second mismatch looks close, but it throws good letters away. On `gardens` and `cardons` it returns 4, and the answer is 6. Allowing any mismatch at all fails on `abb` and `aebc`: it returns 3, and the answer is 2.

### Cost

Each pair of letters is compared once, with constant work. That is O(n × m) time, at most a million pairs here. Only a few numbers are stored, so it is O(1) space.
