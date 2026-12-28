## Check every start

A word can appear many times in `s`, and one match can begin before the last one ends. So we can't stop at the first match, and we can't hurry past it.

The simplest way takes one word at a time and tries every start. Lay the word under `s` there and compare letter by letter. Stop at the first difference. If all `m` letters agree, write the start down.

The word has to fit, so the last start to try is `n - m`. Here `n` and `m` are the lengths of `s` and the word. A word longer than `s` has no start at all, so its list is empty.

The picture below looks for `abaab` in `cababaabaab`.

<figure data-figure="every-start"></figure>

It is correct, because no start is skipped. Starts 3 and 6 both match, and they share two letters.

A common shortcut breaks this. It finds a match, then resumes after the whole word. Here it is on `aaaa` with the word `aa`.

<figure data-figure="jump-past"></figure>

Your language's own search works well if you resume one place after each match, not one word after.

Each word has at most `n` starts, and each start compares at most `m` letters. For `N` words that is O(N × n × m) time. It needs O(1) space beyond the answer. At these limits the worst case is about 7.5 million comparisons, which is fine. On longer text it is the wrong tool, and an interviewer will ask for better.

The waste is easy to see. Start 1 matched three letters and failed. Then starts 2 and 3 went back and read the same letters again.

## Prefix-function scan per word

When start 1 fails, we already know the letters it matched: `aba`, the first three letters of the word. So the word alone can tell us where the next match could begin.

`aba` ends in `a`, and the word begins with `a`. That last letter can be the first letter of a new match. We keep it and read on.

### Build the table

We work this out before reading `s`. A prefix is a run of letters from the start of the word. The picture calls it a front. For each letter, `fail` holds the length of the longest prefix that also ends there, shorter than everything up to that letter.

Let `k` be that length for the letter before. If the next letter agrees with `word[k]`, `k` grows by one. If not, `fail[k - 1]` gives the next shorter prefix to try.

<figure data-figure="fallback"></figure>

This table is called the prefix function. The search that uses it is Knuth-Morris-Pratt, or KMP.

### Read the string once

Now lay the word at start 0 and read `s` from left to right. A letter that agrees adds one to the match. After a mismatch, the table says how many letters to keep, and the word slides until its front lies on them.

A full match does the same. The next match may begin inside this one, so we keep `fail[m - 1]` letters and slide. In the picture below, watch letters 4 and 7. The first is a mismatch and the second is a match, and the word slides both times.

<figure data-figure="slide"></figure>

### Why nothing is missed

A start between the old row and the new one would need more of the last letters to begin the word. The table holds the longest such run, so no row between can fit.

Forgetting the slide after a match is the usual mistake. If you start again from nothing, `aaaa` with the word `aa` gives 0 and 2, and loses 1.

### Cost

Each letter of `s` adds at most one to the match, and each use of the table shortens it. So the table is used at most once per letter on average. One word takes O(n + m) time, and `N` words take O(N × (n + L)), where `L` is the longest word. The table takes O(L) space.
