## Walk both strings with a memo on the gap

A number hides letters, and we don't know which ones. Worse, a run of digits doesn't say where one number ends. `12` may cover 12 letters, or 1 and then 2.

The direct way is to cut every run in every way, then lay the two results side by side and compare them. A run of three digits has four cuts. A string of 40 characters can hold ten such runs, which is about a million layouts. Two strings make a million million pairs. We need to compare while we read, and stop a bad cut early.

### Keep only the gap

Read both strings from the left, one piece at a time. A letter covers one place of the original. A number covers as many places as it says. The gap is how many places `s1` is ahead of `s2`. It is negative when `s2` is ahead.

The rule: **the string that is behind moves.** Its piece closes the gap, or jumps past it.

Step through the third example below. Watch the purple places, where one string is ahead.

<figure data-figure="catch-up"></figure>

Every purple place is a `?`. That is no accident. When the two are level, a letter is only read together with the same letter in the other string. When one is behind, a letter moves it one place, so at most it draws level. Only a number can put a string ahead. So a letter read by the string behind always lands on an unknown letter, and fits.

That is why we can forget everything already read. Two letters meet only when the gap is 0, and there we compare them. When both strings are used up, the gap must be 0 too. For `a2` and `a1` it ends at 1, so the answer is `false`.

### Try every cut, and remember

At a run of digits, try each number it can start with: `1`, then `12`. The digits not used are read later. When the two are level, either string may go first if it has a digit.

The picture below runs this on the fourth example. Each box is one question: this much of `s1` is read, this much of `s2`, and the gap is this. Can the rest be matched?

<figure data-figure="every-reading"></figure>

Two boxes come up a second time, because the same pieces were read in another order. The rest of the match depends only on the two positions and the gap. So the answer is the same, and we keep it the first time. This is dynamic programming, written as recursion with memoization.

Here it saves two calls. On `111a111a111ab` and `111a111a111ac` it takes 642 calls instead of 136,127.

The gap must be part of what we remember. Two cuts can end at the same positions with different gaps, and one may work where the other fails. Remembering only the positions returns `false` for `12` and `233b3`. The right answer is `true`: 2, 3, 3, one letter and 3 make 12.

### Why nothing is missed

Take any original that fits both strings. It fixes one cut of each. Our walk tries every number a run can start with, so it can follow those two cuts, always moving the string that is behind. No letters clash on that path, and it ends level. So the walk finds it.

### Cost

Let `n1` and `n2` be the lengths of the two strings, and `G` the largest gap. A string moves only when it is behind or level, by at most 999, so `G` is at most 999. There are O(n1 · n2 · G) boxes, and each tries a few numbers. That is O(n1 · n2 · G) time, and the same space to remember the answers. Most of those boxes are never reached.
