## Enumerate and deduplicate

Counting orderings is easy when every letter differs. The hard part is a repeated letter: then two different orderings can spell the same string.

The simplest way is to try them all. Number the positions of `s`, so equal letters can be told apart. Go through every ordering of those positions, write down the string it spells, and put it in a set. A set keeps one copy of each string, so its size is the answer.

The picture below does this for `aab`. Watch the lines that share a colour: they are different orderings of the same string.

<figure data-figure="every-ordering"></figure>

Six orderings give only three strings, and every string turns up exactly twice. That is no accident. Take any line and swap its two a's. You get another ordering in the list, with the same string.

This is correct, because no ordering is skipped and no string is counted twice. But `n` letters have `n × (n - 1) × … × 1` orderings, called n factorial and written `n!`. For 15 letters that is 1,307,674,368,000. Spelling each one takes `n` steps, so the time is O(n × n!). When all the letters differ, the set holds all `n!` strings, so the space is O(n × n!) too.

## Count by factorials

We don't need to build the orderings, because we know how often each string repeats. If a letter appears `k` times, its copies can trade places in `k!` ways without changing the string. So every string is counted `k!` times, once for each way.

That gives a short plan:

1. Count how many times each letter appears.
2. Start from `n!`, as if all the letters differed.
3. For each letter that appears `k` times, divide by `k!`.

The picture below runs it on `banana`. Watch the last column: each division makes one letter's copies equal again.

<figure data-figure="take-out-repeats"></figure>

The result is a multinomial coefficient, the number of ways to arrange items when some of them are the same.

### Why it's correct

Take one string and look at the orderings that spell it. Each letter's copies can be put in their places in any order, and one letter's choice doesn't affect another's. For `banana` that is 1 × 6 × 2 = 12 orderings for every string. All 720 orderings fall into groups of 12, so there are 720 ÷ 12 = 60 strings.

Every division is exact. After each one, the result is itself a count: the orderings left when the letters handled so far are treated as equal.

The near miss is dividing by `k` instead of `k!`. For two copies both are 2, so `aab` and `level` still pass. On `aaab` it gives 24 ÷ 3 = 8, but the answer is 4. Three copies have 6 orders, not 3.

### Cost

Counting the letters is one pass. The factorials take about `n` multiplications for `n!`, and at most `n` more for all the letters together. That is O(n) time. The counts hold one number for each different letter, so the space is O(n), and never more than 26 numbers here.

`13!` is already too large for a 32-bit integer, so keep the result in a 64-bit one. `15!` fits easily.
