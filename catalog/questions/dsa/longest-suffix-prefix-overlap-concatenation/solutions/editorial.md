## Try every length

There are two overlaps to measure, one for each order. They are the same problem with the strings swapped. So we write one function, `overlap(a, b)`: the longest suffix of `a` that is also a prefix of `b`.

The simplest way tries every length. The longest possible overlap is the whole shorter string, so start there and go down. For each length, lay the front of `b` under the last letters of `a` and compare. The first length where every letter agrees is the longest overlap.

The picture below joins `abaa` and `ababaab`. The first grid measures the first overlap, the second grid the second. Each row lays one string at one start, and lower rows are shorter overlaps.

<figure data-figure="every-length"></figure>

The overlaps are 1 and 2. The second is longer, so `str2` goes first. Compare the lengths with `>=`, because a tie keeps `str1` first. With `ab` and `ba`, both overlaps are 1, and the answer is `abba`.

It is correct, because no length is skipped. But each row may read almost all of its letters before it fails. Take `aaa…a` and `aaa…ab`, each 100,000 letters long. Measuring the second overlap, from the end of the string with the `b`, takes about 5 billion comparisons. The time is O(min(n, m)²), where `n` and `m` are the two lengths. The space is O(1) beyond the answer.

## Prefix function scan

The rows read the same letters again and again. In the first grid, start 0 agrees on `aba`, and then the next letter differs. We already know those three letters: they are the front of the string we lay down. So that string alone can tell us which row could still fit.

`aba` ends in `a`, and the string begins with `a`. Keep that one letter, slide the string down to it, and read on.

### Build the table

We work this out before the scan. For each letter of `b`, `fail` holds the length of the longest prefix that also ends at that letter. It has to be shorter than everything up to that letter. The picture calls a prefix a front.

Let `k` be that length for the letter before. If the next letter agrees with letter `k` of the string, `k` grows by one. If not, `fail[k - 1]` gives the next shorter prefix to try. When nothing is left to keep, compare with the first letter.

Each string gets its own table. Watch letter 5 of the first one, where the front of three letters can't grow.

<figure data-figure="fallback"></figure>

This table is called the prefix function. It comes from KMP, the Knuth-Morris-Pratt string search.

### Read each string once

Now read `a` from left to right. `start` is the row we are on: the highest row not ruled out yet. A letter that agrees adds one to the match. After a mismatch, the table says how many letters to keep, and `b` slides down to match them.

In the picture below, watch letter 3 in the second grid. One letter is kept, and the row between is never read.

<figure data-figure="slide"></figure>

When `a` ends, the row we are on reaches the end with every letter agreeing. Its length is the overlap.

### Why it is the longest

A skipped row would need more of the last letters to begin `b`. The table holds the longest such run, so no skipped row can fit. Every higher row is ruled out, and higher rows are the longer overlaps.

There is one trap. All of `b` may match before `a` ends, as at start 2 in the second grid. That isn't an overlap, because it stops too early. There is also no next letter of `b` to compare with. So fall back with `fail[m - 1]` before reading on. Starting again from nothing there would lose the overlap of 2, and the answer would come out in the wrong order.

### Cost

Each letter of `a` adds at most one to the match, and each fall back shortens it. So there are at most as many fall backs as letters. Building a table works the same way. Both directions together take O(n + m) time. The two tables take O(n + m) space.
