## Sweep the row until nothing more can be undone

The first press is hard to find. Later presses write over it, so the target may show none of its letters.

Trying every order of presses is hopeless: with 5 starts and only 4 presses there are already 625 lists. So look at the other end. Nothing covers the last press, so its letters are all still there. Somewhere, the target must read the whole stamp.

Take that press off. We can't tell what was under it, so its spots become question marks. And a question mark fits any letter, since the press we took off would cover it anyway. Now look for another start where every spot shows the stamp's letter or a question mark. That press can come just before the ones already undone.

The picture below does this for `stamp = "abc"` and `target = "aaabcbc"`. Watch how each undo makes the next one possible.

<figure data-figure="undo"></figure>

The code tries every start from left to right and undoes each one that fits. An undo on the right can free a start on the left that was already tried. So it passes over the row again, until a whole pass changes nothing.

<figure data-figure="sweeps"></figure>

A start must also show at least one real letter. Without that rule, a start that is all question marks fits on every pass, and the loop never ends.

### Why any start that fits is safe

An undo only turns letters into question marks, and those fit everything. So a start that fits now still fits later, and no choice can block another.

Nothing is missed either. Suppose some order of presses works, and go through it from last to first. Each spot of a press either still shows its letter, or was covered by a later press that is already undone. So every press in that order fits by its turn.

### Cost

With `n` letters in the target and `m` in the stamp, a pass compares up to about n × m letters. Each pass but the last undoes at least one start, so there are at most about `n` passes. That is O(n² × m) time and O(n) space.

## Undo ready windows from a queue

Four passes tried 20 starts to undo four. Most of those tries saw the same letters as before. A start's answer changes only when one of its own spots changes, so an undo should tell the starts that share its spots, and no others.

Call the spots under one start its window. For each window, count the spots that fit: the stamp's letter, or a question mark. When a letter turns into a question mark, each window over it that didn't fit there gains one. A window whose count reaches `m` is ready, and it waits in a queue.

The picture below runs this on the same example. Watch the `fit` column: a start joins the queue at the moment its count is full.

<figure data-figure="queue"></figure>

A window can be ready with nothing left to undo, like start 3 here. Skip it.

### When there is no answer

The queue can empty while a letter is still showing. The picture below runs the second example, `stamp = "aba"` and `target = "aabab"`.

<figure data-figure="stuck"></figure>

Two starts were undone, but returning them would be wrong. So check the row at the end, and return an empty list if any letter is left.

### The trap

We undo the last press first, so the list is backwards. The picture below presses the starts in the order they were undone.

<figure data-figure="replay"></figure>

Start 2 had to be on top, but it was pressed first and written over. Return the list turned round. For `stamp = "xyz"` and `target = "xyxyz"`, the answer is `[0, 2]`, and `[2, 0]` makes `xyzyz`.

The limit of 10 × n presses is never a worry. Each undo removes at least one letter, so there are at most `n` presses.

### Cost

Each spot turns into a question mark once, and then updates at most `m` windows. Filling the counts at the start also compares n × m letters at most. That is O(n × m) time. The row, the counts and the queue take O(n + m) space with the stamp.
