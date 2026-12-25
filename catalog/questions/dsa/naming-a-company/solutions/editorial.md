## Try every ordered pair

Swapping two first letters is easy. The hard part is that either new word may already be in the list, and there are far too many pairs to check.

Still, start with the direct way. Put all the ideas in a set, so a word can be looked up quickly. For every ordered pair, build the two new words and look both up. Count the pair when neither is there.

The picture below runs this on `dog`, `cog` and `mouse`. Watch the two words each swap makes.

<figure data-figure="every-pair"></figure>

Each valid pair makes its own name. From a name such as `cog mouse` you could swap the letters back and find the two ideas, in order. So counting pairs counts distinct names.

This is correct, because it tries every pair. But 50,000 ideas make about 2.5 billion ordered pairs. With `L` as the length of the longest word, that is O(n² × L) time. The set takes O(n × L) space.

## Group by first letter, then count the free tails

Look at what a swap keeps. Each word keeps its tail, which is everything after the first letter. Only the first letter is new.

Take `bat` and any idea that starts with `c`. `bat` always becomes `cat`. If `cat` is in the list, `bat` fails with every `c` word at once, so there is no need to try them one by one.

In general, a `b` word fails with every `c` word when its tail also appears in the `c` group. The same holds the other way round. Call the other tails free. **Any free `b` word works with any free `c` word**, so their counts multiply.

So put each idea's tail into a group for its first letter. For two different letters, `shared` is the set of tails in both groups. Then the number of valid pairs is:

`(size of group a - shared) × (size of group b - shared)`

The picture below runs this on `bat`, `big`, `cat`, `cup`, `dig` and `dog`. Watch each shared tail cross out a whole row and a whole column of the block.

<figure data-figure="blocks"></figure>

This way of splitting items by a common part, here the first letter, is called grouping with a hash map or an array of sets.

### Why nothing is missed

Two ideas with the same first letter never count. Swapping equal letters gives back the same two words, and both are listed. Every other ordered pair sits in exactly one block.

Inside a block, a new word is the other group's letter followed by an old tail. It is listed exactly when that tail is in the other group. So the crossed-out pairs are exactly the ones that fail.

Both new words must be checked. Take `ab`, `cd` and `ad`. Swapping `ab` and `cd` gives `cb`, which is new, and `ad`, which is listed. A solution that looks only at the first new word counts pairs here, but the answer is 0.

### Cost

Building the groups reads every letter once. Then each group is compared with the 25 others, so each tail is looked up at most 25 times. That is O(26 × n × L) time, which grows in step with the input. The groups hold every tail, so the space is O(n × L).

The answer can be larger than 2,147,483,647, the most a signed 32-bit integer holds. Use a 64-bit integer for the total.
