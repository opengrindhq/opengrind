## Shift every prefix in turn

One shift moves many letters, so the same letter gets moved again and again. The first letter is moved by every shift in the list.

The simplest way does just what the question says. For each index `i`, take the letters from 0 to `i`, called a prefix, and move each one forward by `shifts[i]`.

The picture below runs this on `s = "stone"` with `shifts = [3, 0, 5, 20, 2]`. Watch how many cells turn blue: each one is a letter visited.

<figure data-figure="each-prefix"></figure>

This is correct, because every shift is applied to every letter it reaches. But the visits grow as 1 + 2 + 3 and so on. For 100,000 letters that is about 5 billion visits. It takes O(n²) time, and O(n) space for the letters being changed.

## Add the shifts from the end

Forget the order of the shifts for a moment and look at one letter. Moving it 3 steps and then 5 is the same as moving it 8 steps once. So a letter only needs its total.

Which shifts are in that total? The shift at index `i` reaches back to index 0, so it moves letter `j` whenever `i` is `j` or later. Letter `j` needs `shifts[j]` and every shift after it.

Now compare two neighbours. **Letter `j` needs everything letter `j + 1` needs, plus one more shift, its own.** So if we start at the last letter and walk back, each total is the one before it plus a single number.

The picture below lays the shifts out so that each column holds what one letter needs. At each step the blue cells are already added up. Only the orange one is new.

<figure data-figure="from-the-end"></figure>

This sum of everything from a position to the end is called a suffix sum. We only need the latest one, so a single variable, `total`, holds it.

### Going round the alphabet

26 steps bring any letter back to itself. So a total of 27 moves a letter exactly as far as a total of 1. The code keeps only the remainder after dividing by 26.

It does this at every step, not just at the end. With 100,000 shifts of up to a billion each, the full sum can reach 100 trillion. That overflows a 32-bit integer in C++ and Java. The test `huge-same` has only seven shifts, and they are already enough.

The letter itself can also run past `z`. Count letters from 0 for `a`, add the total, and take the remainder again. On `s = "zz"` with `shifts = [1, 1]`, that is what turns the second `z` into `a`.

### Why nothing is missed

When the walk reaches letter `j`, `total` has taken in the shifts from `j` to the end. Those are all the shifts that move letter `j`, and no others.

The direction matters. A total built from the front holds the shifts before `j`, which never touch that letter. On `s = "ab"` with `shifts = [1, 0]`, the front total moves `b` to `c`. The right answer is `bb`, because the first shift doesn't reach `b`.

### Cost

Each letter takes one addition and one move, so this is O(n) time. Besides the answer, we store only `total`, so it is O(1) extra space.
