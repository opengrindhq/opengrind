## Decide one letter at a time

One answer is easy to make: delete some letters and read what is left. The hard part is making all of them, with no set of positions missed or used twice.

The first try is one loop for each kept letter. One loop lists the answers of one letter. Two nested loops list the answers of two letters. But a string of 16 letters needs answers of every length up to 16, so it needs up to 16 nested loops. Together they do no wasted work: they build the 2^n - 1 answers of `n` letters, each up to `n` long. The trouble is the code, which would change with the length of the string.

So stop thinking about how many letters to keep. Look at one letter instead. It has two choices: drop it or keep it. Then the next letter has the same two choices, whatever happened before. That is one small function, used again for each letter.

The picture below runs it on `ba`. Watch the four boxes in the last column: each one is a different way to choose.

<figure data-figure="choices"></figure>

In code, `build(i)` decides the letter at position `i`. It drops the letter and calls itself for the next position. Then it adds the letter to `chosen`, calls itself again, and takes the letter back off. This is called backtracking. When `i` passes the last letter, `chosen` is one answer, saved unless it is empty.

### Why it is correct

Take any answer and the positions it keeps. Each letter is then either kept or dropped, so only one path of choices leads there. So every set of kept positions comes up exactly once. The letters are added from left to right, so they stay in their original order.

### The traps

**Using a set to hold the answers.** Two equal letters are still two positions, so the same string can be returned more than once. The picture below runs a set on `aa`, the test `double-letter`.

<figure data-figure="same-letters"></figure>

**Taking only side-by-side pieces.** The picture below shows an answer that this never makes, on the test `hello-gap`. Of the 31 answers for `hello`, only 15 are such pieces.

<figure data-figure="gap"></figure>

**Not taking the letter back off.** On `ab`, the kept `b` is still in `chosen` when `a` is added, so the walk saves `ba`. The test `two-letters-typical` catches it.

**Saving the empty string.** The path that drops every letter keeps nothing. Even a string of one letter has that path, so `single-letter` catches it.

### Cost

Each letter doubles the number of paths, so `n` letters give 2^n paths. One of them keeps nothing, which leaves 2^n - 1 answers. For 16 letters that is 65,535.

Writing out one answer takes up to `n` steps, so the time is O(n × 2^n). This does no less work than the nested loops: it is only simpler to write. No method can do much better, because all those letters must be returned.

Besides the answers, we hold only `chosen` and the open calls. Both grow to about `n`, so the extra space is O(n).
