## Double the list one number at a time

The hard part is missing none and repeating none. Picking subsets by hand loses track quickly.

Look at it one number at a time. A subset either takes a number or skips it. That is one yes-or-no choice for each number, and each set of choices gives a different subset.

The tree below makes those choices for the first example. Follow any path down. Where it ends is one subset.

<figure data-figure="choices"></figure>

Every new number splits each subset in two. So the count doubles: two, then four, then eight. A list of `n` numbers has 2^n subsets.

That doubling is also the method. Start with one subset, the empty one. For the next number, keep every subset you have. Then add a copy of each with the number in it.

The old subsets are the "skip" choices. The copies are the "take" choices. This is often called the iterative, or cascading, way to build the power set.

The picture below runs the code on the first example. Watch the highlighted cells. Each pass adds as many new subsets as there were before it.

<figure data-figure="doubling"></figure>

The answer is right because of one fact, true after every pass. `result` holds every subset of the numbers seen so far, each exactly once. A new subset either has the new number or lacks it, and the pass keeps both kinds.

Make a copy before adding the number. Changing a subset in place would alter one that is already in the answer. The empty subset would be lost that way too.

Zero is an ordinary number. A shortcut that skips it, perhaps by testing `if num`, drops every subset that holds zero. The picture below shows every subset of `[9, 0, -9]`. The crossed ones are never built. The pass for zero adds nothing, so half the answer is gone.

<figure data-figure="skipped-zero"></figure>

Interviewers often expect the same choices written as recursion. Call the function once to skip a number, and once to take it. It builds the same subsets and costs the same.

Each subset is written out in full. There are 2^n of them, each with up to `n` numbers. So the time is O(n × 2^n). The answer itself takes O(n × 2^n) space. No method can beat that, because the output alone is that large.
