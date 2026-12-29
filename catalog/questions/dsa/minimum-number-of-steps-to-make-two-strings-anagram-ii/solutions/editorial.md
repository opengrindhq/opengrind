## Tally the letters of both strings

A step can go into either string, and it can append any letter. That looks like a lot of choices. But we only ever append a letter that one string is short of.

So which letters is each string short of? We could take each letter of `s` and scan `t` for an equal letter that is still free. Every letter left without a partner, in either string, needs one step. That is correct, but two strings of 200,000 letters could take 40 billion comparisons. That is too slow.

### Count instead of searching

The scans only find out how many of each letter have a partner. Two totals tell us that: how often `s` has the letter, and how often `t` has it. The positions never matter.

So keep one number for each of the 26 letters, in a list called `counts`. A letter of `s` adds one to its number. A letter of `t` takes one away.

The picture below runs this on `s = "llama"` and `t = "mole"`. Watch the count of `l`: `s` raises it to 2, and the `l` of `t` brings it down to 1.

<figure data-figure="tally"></figure>

Each count is now the gap for one letter. Above zero, `t` is short of it. Below zero, `s` is short of it. At zero, both strings have as many.

### Add up the gaps

One step appends one letter, so it moves one count by one. A count of 2 needs two steps, and so does a count of -2. The answer is the sum of the distances from zero.

The picture below adds them up. Each step appends the missing letters, so you can watch both strings grow.

<figure data-figure="add-gaps"></figure>

### Why it is correct

These steps are enough. Each missing letter goes to the string that is short of it, so every count ends at zero.

Fewer can't work. The strings are anagrams only when all counts are zero. Each step moves one count by one, so it takes at most one off the sum.

### The trap: steps go into both strings

It is tempting to add up only the counts above zero. That works when the strings are equally long and a step changes a letter, because one change fixes a gap on both sides. Here a step only appends, so each side needs its own steps. The next picture tries the shortcut on `ab` and `abc`.

<figure data-figure="only-into-t"></figure>

Adding the counts with their signs fails too. For `a` and `b` the counts are 1 and -1, which add up to 0, but the answer is 2. Take each distance from zero first, then add.

### Cost

Each letter is read once, and then 26 counts are added up. With `n` letters in `s` and `m` in `t`, that is O(n + m) time. The list always has 26 counts, so the extra space is O(1). Keeping a count for each kind of item is called frequency counting.
