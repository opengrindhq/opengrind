## Count the letters in every substring

A repeated letter adds to the appeal of some substrings and not of others. So counting the letters of the whole string doesn't give the answer. The plain way is to look at every substring.

Fix a start, and move the end one letter at a time. Keep `seen`, the set of letters met since that start. Its size is the appeal. A new letter makes the set bigger, and a repeated one leaves it alone.

The picture below runs this on the third example, one substring for each cell of the grid.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the total is right. But 100,000 letters make about 5 billion substrings. That is O(n²) time, which is too slow. The space is O(1), since the set holds at most 26 letters.

## Keep the sum for the substrings ending here

Look along a row of that grid. Each appeal is the one before it, or one more. So we shouldn't have to count any substring from nothing.

Take all the substrings that end at one position, and add the next letter to each. The picture below does this for the last `e` of the fourth example. Watch which appeals go up.

<figure data-figure="one-more-letter"></figure>

A substring gains one only if it didn't hold the letter yet. Those are the substrings that start after the letter's last copy. We don't look at them one by one. If the letter is now at `i` and its last copy was at `last`, there are `i - last` of them. The new letter alone is one of these.

So keep two things:

- **`last_seen`:** the last position of each letter, or -1 if it hasn't appeared.
- **`ending_here`:** the sum of the appeals of all substrings that end at the current letter.

Each letter adds `i - last` to `ending_here`. Then `ending_here` is added to the total. The picture below runs this on the fourth example. Each step settles one column of the grid, in one subtraction. Green cells gain the new letter, and orange ones already had it.

<figure data-figure="one-pass"></figure>

The columns add up to 1, 3, 4, 8 and 10, which makes 26. Brute force would have counted all 15 substrings. This is a small dynamic programming step: each column's sum comes from the one before it.

### Why it is right

Every substring ends at exactly one position, so it sits in exactly one column. A substring in column `i` is either one from the column before with a letter added, or the new letter alone. Adding a letter can raise an appeal by one at most. It does so exactly when the start is after `last`. So `ending_here` is right at every step, and so is the total.

### Two traps

- **Using 0 for a letter not seen yet.** Then the start at position 0 is never counted. On `q` that gives 0, but the answer is 1. Use -1.
- **Keeping a letter's first position, not its last.** Update `last_seen` at every copy. On `zzzzz` the mistake gives 25, but the answer is 15.

The total can pass 100 billion, so C++ and Java need a 64-bit integer for it. `ending_here` stays small: at most 26 for each of 100,000 starts.

### Cost

Each letter costs one subtraction and two additions, so the time is O(n). We keep one position for each of 26 letters, so the space is O(1).
