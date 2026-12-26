## Extend from every start

Finding valid pieces is easy: each letter must follow the one before it, with `a` after `z`. The hard part is counting each text once, because the same piece can appear in many places.

Start with a plain walk. From each position, take one more letter for as long as it follows on. Every piece on the way is valid. When a letter doesn't follow, stop: any longer piece from this start would hold the same break.

How do we spot a repeat without comparing texts? Pick a last letter and a length, say `b` and 3. Only one valid piece fits, `zab`, because the letters before `b` are forced. So mark each piece by those two facts, its last letter and its length.

The picture below runs this on `yzzab`. The grid has one cell for each last letter and length. Watch the second `z`: its cell is already filled, so it adds nothing.

<figure data-figure="every-start"></figure>

This is correct, but a long run is walked again from every start inside it. If `s` is the alphabet over and over, 100,000 letters long, that is about 5 billion steps. The time is O(n × r), where r is the length of the longest run. The marks take 26 × n space, which is O(n).

## Keep the longest run that ends at each letter

Look at the finished grid again. Each row is filled from the left, with no gaps. That is no accident.

Take the valid piece `zab`. Cut letters off its front and you get `ab`, then `b`. Both are valid, and both end in `b`. So one piece of length 3 fills the first three cells of its row. **The longest run that ends at a letter fills every cell that letter's row will ever have.**

So we don't need the pieces at all. One number for each letter is enough: the length of the longest run that ends there.

Read the string once and keep `run`, the length of the run that ends at the current letter. If the letter follows the one before, `run` grows by one. If not, it goes back to 1. Then `best` for that letter keeps the larger of its old value and `run`.

The picture below does this on the same string. Watch the second `z`, where a shorter run changes nothing, and then `a`, where the alphabet wraps.

<figure data-figure="one-pass"></figure>

The answer is the sum of `best`: 1 + 2 + 2 + 3 = 8. This is dynamic programming, since each run is worked out from the run just before it.

### Why it is correct

Every valid piece of `s` ends at some position, inside the run that ends there. So its length is at most `best` for its last letter, and its cell is counted. Every counted cell is an ending of a real run, so it is a real piece of `s`. And one cell is one text, so nothing counts twice.

Keep the larger value, not the latest one. On `abczbc`, the run `abc` gives `b` a 2 and `c` a 3. The later `bc` gives them only 1 and 2. Overwriting returns 5 instead of 7, because `ab` and `abc` are lost.

Mind the wrap too. From `z` to `a` the letter number drops from 25 to 0, so compare the difference modulo 26. In C++, Java and JavaScript, add 26 before taking the remainder, or it comes out negative.

### Cost

Each letter takes a constant amount of work, so the time is O(n). The 26 numbers in `best` don't grow with the string, so the space is O(1).
