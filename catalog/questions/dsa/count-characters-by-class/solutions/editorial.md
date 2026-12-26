## One pass over the text

Counting is the easy part. The care goes into two questions: which characters belong to a group, and where the reading ends.

A first try might read the text three times: once for letters, once for digits, once for whitespace. That is correct if every reading ends at the same place. But it reads each character three times, and it repeats the check for the dollar sign in three loops.

One reading is enough. The three groups share no character, so each character can raise at most one count. We keep all three counts side by side and update them as we go. This saves two readings. The time still grows in step with the text, so the gain is mostly shorter code.

The picture below reads `ab 12<tab>c$xyz`. Each row is one character, with the three counts so far beside it. Watch each row: at most one count goes up, and the others stay.

<figure data-figure="walk"></figure>

At the dollar sign the loop ends, before any group is checked. The characters `xyz` are never read, and the last counts are the answer.

### Characters in no group

Some characters are read but not counted. The next picture starts with a capital `A`. It is not between `a` and `z`, so no count changes and the reading goes on. A newline counts as whitespace, just like a space or a tab.

<figure data-figure="no-group"></figure>

### Why it's correct

Every character before the first dollar sign is read exactly once, so none is missed or counted twice. Each check names exactly the characters the task lists. Nothing after the sign is read, so nothing there can change a count. If there is no dollar sign, the loop ends with the text. An empty text gives `[0, 0, 0]`.

### The traps

**Reading past the dollar sign.** The sign is in no group, so code without the stop simply reads on. The picture below runs that mistake on `abc$1 2 3`. The counts are right at the sign, and wrong after it.

<figure data-figure="read-on"></figure>

**Using the language's own checks.** Python's `isalpha` says yes to a capital letter and to an accented letter such as `é`. The picture below runs it on `A1 b<newline>$`: it finds two letters, where only `b` counts.

<figure data-figure="own-checks"></figure>

`isspace` says yes to a carriage return, which is not one of our three whitespace characters. Compare with `a` to `z`, `0` to `9`, and the three whitespace characters directly.

### Cost

Each character is read at most once, and each one needs a few comparisons. For a text of n characters the time is O(n). Three counts are kept however long the text is, so the extra space is O(1). The Java solution first copies the text into an array, which takes O(n) space. Reading with `charAt` avoids the copy.
