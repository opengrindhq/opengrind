## Write a held letter once nothing smaller is left

The robot has a choice at almost every step: write the letter at the end of `t`, or take one more from `s`. Write too early, and a larger letter lands in front. Wait too long, and the letter gets covered.

We could try every order of the two actions and keep the smallest result. But 10 letters already allow 16,796 orders, and `s` can have 100,000. We need to know the right action each time.

### When to write, and when to wait

Think of `t` as a pile, with its last letter on top. Only two kinds of letter can be written next: the top of the pile, or a letter still to come. Everything under the top is stuck until the top leaves.

So compare the top with the smallest letter still to come.

**Something still to come is smaller.** The top waits. Two strings are decided at the first place they differ, so the smaller letter should be on paper first. Take the next letter.

**Nothing still to come is smaller.** Write the top now. No other letter can do better in this place.

### Know the smallest letter still to come

Looking through the rest of `s` at every step would take O(n²) time. One pass from the right finds every answer in advance. The smallest letter from a position on is either the letter there or the smallest from the next position on.

The picture below fills this row for the fourth example. Watch the `a`: once it is found, every cell to its left keeps it.

<figure data-figure="later"></figure>

This row is called a suffix minimum array. A suffix is the part of a string from some position to its end.

### Walk through the letters

After taking the letter at position `i`, the letters still to come start at `i + 1`. So the code reads `suffix_min[i + 1]`. The picture writes that value under the letter at `i`, as "smallest after it".

Watch the first `b` and `d`. They wait for the `a`. The `d` then waits for `c`, and the `b` stays stuck under it until the `d` leaves.

<figure data-figure="walk"></figure>

The pile is a stack: letters are added and removed only at the top. Taking the best letter at each step, and never going back, makes this a greedy method.

### Why writing now is safe

Take any plan that writes the top letter later instead. Every letter it writes before that one is still to come now, and none of them is smaller. So move the top letter in front of them. The robot can do that, and the paper doesn't get larger. Waiting never wins.

This covers a tie too. The version below waits on a tie. On `aba`, the first `a` gets covered by `b` and comes out last.

<figure data-figure="tie"></figure>

So the comparison must be `<=`, not `<`. The writing also needs a `while`, not an `if`. Each letter that leaves uncovers another, and that one may be ready too.

### Nothing is left behind

After the last letter is taken, nothing is still to come. The mark `{` stands for that, and it sorts after `z`. Every letter passes the comparison, so the same loop empties the pile.

### Cost

Filling the row takes one pass. Then each letter is taken once and written once, so all the turns of the `while` add up to `n`. That is O(n) time. The row, the pile and the paper each hold up to about `n` letters, so it takes O(n) space.
