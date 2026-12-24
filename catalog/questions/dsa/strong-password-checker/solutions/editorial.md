## Greedy over stretches

One edit can fix several problems at once, so the fixes can't simply be added up. We need to know which of them can share an edit.

Trying every series of edits is hopeless. Even one edit on a password of 50 characters has thousands of choices. So count what is wrong instead.

- **Missing kinds.** Count how many of lowercase, uppercase and digit are absent.
- **Stretches.** A stretch is one character repeated three or more times in a row. Replacing every third character breaks it up, so a stretch of length `L` needs `L // 3` replacements.

The picture below counts the replacements for the fourth example. Watch the tinted cells: each is one replacement.

<figure data-figure="every-third"></figure>

### Short and middle lengths

**From 6 to 20 characters,** the answer is the larger of the two counts. A replacement that breaks a stretch can also be a missing kind, so one edit does both jobs. In `aaa111`, two replacements break the stretches, and one of them is the uppercase letter.

**Below 6 characters,** the password needs `6 - n` insertions. The answer is the larger of that and the missing kinds. The stretches add nothing: an insertion splits one. Five equal characters need two edits, and two kinds are missing there anyway.

### Too long: deletions that also save

Above 20 characters, `n - 20` deletions are forced. A deletion never adds a missing kind, but it can shorten a stretch. If we choose well, fewer replacements are left.

Deleting saves a replacement only when it reaches back to the stretch's last tinted cell. The price depends on how far that cell is from the end:

| Length divided by 3 leaves | Deletions to save one replacement |
|---|---|
| 0 | 1 |
| 1 | 2 |
| 2 | 3 |

Every saving is worth the same, one replacement, so buy the cheapest first. This is a greedy choice. The picture below spends the four forced deletions of the fourth example. Watch which cells are crossed out, and when a tinted one goes.

<figure data-figure="spend"></figure>

After its first saving, every stretch has a length that leaves 2. So each later saving costs three deletions. One last line in the code spends whatever is left at that price.

### Why it's correct

Within one stretch, the first saving is the cheapest and the later ones cost three. So taking the cheapest saving anywhere never blocks a better one. The answer is the forced deletions plus the larger of the missing kinds and the replacements left. Deleting more than we must doesn't help, because a replacement can break the same stretch and add a kind too.

A tempting shortcut is to keep cutting the longest stretch. The picture below does that to the same password.

<figure data-figure="longest-first"></figure>

It ends with 7 edits, not 6. The longest stretch is often not the one closest to a saving.

One detail in the code looks odd. The third round may also charge a stretch already cut to 2 characters. That is harmless: three deletions lower the count by one, the same price as anywhere else by then. If the count dips below zero, the last line brings it back to zero.

### Cost

Finding the kinds and the stretches reads the password a fixed number of times. The three rounds visit each stretch three times. That is O(n) time. The list of stretch lengths takes O(n) space.
