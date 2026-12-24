## Try every choice of copy for each letter

A letter can sit at several positions on the dial. The one you pick decides where the next turn starts.

So the nearest one can be a bad choice. The picture below spells "tea" that way. Watch what the first t costs the second letter.

<figure data-figure="nearest"></figure>

We can't tell from the first turn alone which t is right. The plain way is to try them all. For each letter, land on every position that holds it, then spell the rest of the word from there. Keep the cheapest total. The turn between two positions is the shorter way round.

The picture below does this for "xzx" on a dial of four letters. Each line down the tree spells one letter. Watch for the same question coming up twice.

<figure data-figure="every-choice"></figure>

This is correct, because no choice is skipped. But the choices multiply. If every letter sits at two positions, a word of 100 letters has 2^100 ways to be spelled. In general that is O(c^m) time, where `m` is the length of the word and `c` is the most copies any letter has. The recursion goes `m` calls deep, and the lists of positions hold all `r` letters of the dial, so the space is O(m + r).

## Table of best costs from the end of the word

The orange boxes in the tree asked the same thing twice. That happens because the rest of the word doesn't care how you got here. Its cost depends on two things only: which letter comes next, and which position is under the pointer.

So keep one number for each such pair: the fewest steps to spell from that letter to the end. A cell compares every position `q` that holds its letter. Each one costs the turns to `q`, plus one press, plus the cost of the rest from `q`.

The rest has to be known first, so start at the end of the word. With nothing left to spell, every position costs 0. Then add one letter at a time, going back to the first. The picture below fills these costs for the same word. Watch each new cell read the row below it.

<figure data-figure="costs"></figure>

This is dynamic programming: each answer is built from smaller answers that are already final. Only two rows are ever needed. The code calls the finished one `cost` and the new one `row`.

### Why it is correct

The first press for the rest of the word must land on some position that holds the next letter, and the cell compares all of them. After that press, the cheapest way to finish is already in the row below. So no better spelling is missed. The nearest letter gets no special treatment: on "tea", the farther t wins because its rest is cheaper.

Two mistakes break it:

- **Counting turns one way only.** On `ring = "abcdef"` and `key = "fa"`, the f is one turn back, not five forward. Going only forward gives 8, but the answer is 4.
- **Writing the new costs over the old ones.** A cell must read the row below as it was. Keep the two rows apart until the new one is full.

### Cost

There are `m` rows of `r` cells, and each cell looks at no more than `r` positions. That is O(m × r²) time. With 100 letters each, it is at most a million checks. The two rows and the lists of positions take O(r) space.
