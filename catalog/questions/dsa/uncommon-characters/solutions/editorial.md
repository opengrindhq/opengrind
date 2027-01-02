## Compare the two letter sets

One string can't tell you that a letter is uncommon. An `l` in `apple` counts only if `pear` has no `l` anywhere.

The direct way is to go and look. Take each letter of `s1` and scan all of `s2` for it, then do the same for `s2` against `s1`. That is correct once you drop the repeats and sort. But a letter that is missing from the other string costs a scan of the whole string, and every repeat of it pays again. With 50,000 letters in each, the two directions can take 5 billion comparisons.

### Repeats tell us nothing

We only ask whether a string has a letter, never how often. So keep one copy of each letter. A set does this: it holds each value once, and it says in about one step whether it holds a value.

The picture below reads `apple` into a set called `in1`. Watch the second `p`.

<figure data-figure="collect"></figure>

There are only 26 letters, so a set never grows past 26, however long its string is. Each string is read once, and after that we never go back to it.

### Ask both sets

Now take every letter that either string uses, in alphabetical order, and ask both sets about it:

- If both hold it, leave it out.
- If exactly one holds it, keep it.

The picture below does this for `apple` and `pear`. Look for a letter with one white box: that is an uncommon letter.

<figure data-figure="compare"></figure>

The code says "exactly one" by checking that the two sets give different answers. The letters in exactly one of two sets are called their symmetric difference.

The Python code sorts the letters it found. The other three languages keep a yes or no for each of the 26 letters and go from `a` to `z`. A letter in neither string gives two equal answers, no and no, so it is left out.

### Why it's correct

A set holds exactly the letters of its string, so its answer is the string's answer. Every letter in either string is checked, so no uncommon letter is missed. Each is checked once and in order, so the result has no repeats and is already in alphabetical order.

The common slip is to go through the letters of `s1` only. The picture below tries it on `abc` and `bd`.

<figure data-figure="one-sided"></figure>

Another slip is to compare how many times each letter appears. On `aaaa` and `aaa` the counts differ, but `a` is in both strings. The answer is an empty string.

### Cost

Reading the strings takes one step per letter. Say they have `n` and `m` letters. The comparison looks at 26 letters at most, and so does the sort, so the time is O(n + m). For the longest strings that is about 100,000 steps. The sets and the result hold at most 26 letters each, so the space is O(1).
