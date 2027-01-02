## Build everything, then drop repeats

A string can start with any letter, go on with any other, and stop at any length from three up. Doing that by hand, it's easy to miss one or write one twice.

The plainest way to miss nothing is to build everything. Start with the empty string. Add every letter to it, then every letter to each result, one length at a time. From length three on, record a string if its letters are all different.

The picture below does this with the three letters of the first example. Each grid holds the strings of one length. Watch how few strings in the last grid are green.

<figure data-figure="try-all"></figure>

Nothing is missed, because every string of every length is built. But most of the work is thrown away: 27 strings of three letters, and only 6 count.

### Cost

With `n` letters there are `n^n` strings of the full length, and making each one takes up to `n` steps. So this takes O(n × n^n) time. It keeps all strings of one length at once, which is O(n × n^n) space. Seven letters build 960,799 strings to find 13,650.

## Extend with unused characters

Look at `xx` in the grid of two letters. It uses a letter twice, and adding more letters can't mend that. So everything grown from it is lost too.

The better approach never builds it: only add a letter that is still free. We keep one string, and one flag for each letter that says whether it's used. At each place, we go through the letters in order:

1. Skip a letter that is used.
2. Mark a free letter as used, add it, and go on to the next place.
3. When we come back, take the letter off and mark it free. Then try the next one.

Step 3 lets one string do the work of them all. This is called backtracking: make a choice, explore everything after it, undo it.

The picture below shows the same strings as before. Blue is the way to the new string, and a cross marks what is never built.

<figure data-figure="skip-used"></figure>

### Record, then keep going

The task asks for length three *or more*. So we record the string at three letters and don't go back yet. If a letter is still free, adding it makes another string to record. Here is part of the third example, which has four letters.

<figure data-figure="keep-going"></figure>

With fewer than three letters, no string ever gets long enough, so the list stays empty.

### Why it's correct

Every place tries every free letter, so any string you can name is reached: follow its letters from left to right. It is reached only once, because two different paths part at some place with two different letters. Used letters are skipped, so no string holds a repeat.

Two slips are common. Forgetting to free a letter in step 3 leaves later strings without it: the first example then returns only `xyz`. Going back as soon as a string has three letters misses the longer ones: `four-letters` then returns 24 strings, not 48.

### Cost

There are `n!` strings of full length, and fewer than `2 × n!` shorter ones. Each string gets one pass over the `n` letters, and recording it copies at most `n` letters. So this takes O(n × n!) time.

Seven letters now build 13,699 strings instead of 960,799. Besides the answer, we keep one string, the flags, and one call for each letter in the string. That is O(n) space.
