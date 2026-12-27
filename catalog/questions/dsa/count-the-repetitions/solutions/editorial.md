## Precompute one copy of s1 for each start

The long string is one short string over and over, but a match can run across the joins between copies. And it can have 100 million letters, too many to want to read one by one.

### Reading every letter

First, forget the groups. Count how many whole copies of `s2` fit in the long string, then divide by `n2`.

To count them, keep your **place** in `s2`: the index of the letter needed next. Read the long string from the front. If a letter is the one needed, take it and move on one place. Otherwise delete it. After the last letter of `s2`, add one to the count and go back to place 0.

Taking a letter as soon as it fits is safe. Waiting for a later one leaves less of the string for everything after it.

This is correct, but it reads every letter of every copy. At the largest sizes, the same hundred letters come round a million times.

### Can each copy be counted alone?

It is tempting to search one copy of `s1` and multiply by `n1`. The picture below starts afresh at every copy, on `s1 = "ba"`, `n1 = 2`, `s2 = "ab"` and `n2 = 1`. Watch the marker in `s2` when the second copy begins.

<figure data-figure="fresh-start"></figure>

The code forgot that `a` was already taken. So something must carry over from one copy to the next. That something is only the place in `s2`. Which letters were taken, and from where, no longer matters.

### One copy, from every place

Every copy of `s1` has the same letters. So **what a copy does depends only on the place it starts at**, and `s2` has at most 100 places.

Read one copy from each place, once. Write down two things: the place it ends at, and how many whole copies of `s2` it finishes. The picture below does this for the last example, `s1 = "acba"` and `s2 = "abc"`. Watch the row for place 2: it finishes one `abc`, then begins another.

<figure data-figure="one-copy"></figure>

### Then one lookup for each copy

Now go through the `n1` copies without reading them. Look up the current place, add what that copy finishes, and move to the place where it ends. The next copy starts there.

<figure data-figure="all-copies"></figure>

The total is 3 whole `abc`. Each group needs `n2 = 2` of them, so divide and round down: the answer is 1.

This is the same walk as reading every letter, only taken one copy at a time. So it gives the same count. The rows we built are often called a transition table.

### The traps

Divide only at the end. In the first example, each copy of `xyz` finishes one `yz` and a group needs two. Dividing inside each copy gives 0 every time, but the answer is 2.

Divide by `n2`, not `n1`. The first example has 5 whole `yz` from 5 copies. Dividing by 5 gives 1.

### Cost

Write `a` for the length of `s1` and `b` for the length of `s2`. Reading one copy from each place takes `a · b` steps, at most 10,000. The lookups take one step for each copy. Together that is O(a · b + n1) time. We store two numbers for each place, so it is O(b) space.
