## Double the list one number at a time

The hard part is missing none and repeating none. Picking subsets by hand loses track quickly.

Look at it one number at a time. A subset either takes a number or skips it. That is one yes-or-no choice for each number, and each set of choices gives a different subset.

The tree below makes those choices for the first example. Step down it one number at a time. At the last step, one path is tinted: it is the only way to reach `[4]`. Every other subset has one path of its own too.

<figure data-figure="choices"></figure>

Every new number splits each subset in two. So the count doubles: two, then four, then eight. A list of `n` numbers has 2^n subsets.

That doubling is also the method. Start with one subset, the empty one. For the next number, keep every subset you have. Then add a copy of each with the number in it.

The kept subsets are the "skip" choices. The copies are the "take" choices. This is often called the iterative, or cascading, way to build the power set.

The picture below runs the code on `[9, 0, -9]`. The tree now grows sideways, and each step fills one column. Every subset in the column before leads to two boxes. The plain box keeps it. The tinted box is its copy, with the new number added. The last column is the answer.

<figure data-figure="doubling"></figure>

### Why nothing is missed or repeated

One fact holds after every pass. `result` has every subset of the numbers seen so far, each exactly once. Take any subset of one more number. If it lacks that number, it was already there and was kept. If it has the number, it is the copy of a subset that was already there. Kept subsets never hold the new number and copies always do, so no two are the same.

Make a copy before adding the number. Changing a subset in place would alter one that is already in the answer. The empty subset would be lost that way too.

### The zero trap

Zero is an ordinary number. A shortcut such as `if num` treats it as missing, so no copies are made for it.

The picture below shows what that costs on the same list. Green boxes are built and crossed ones never are. At zero the column should double, but it stays at two. Everything that would have grown from the missing copies goes with them. So half of the answer is gone.

<figure data-figure="skipped-zero"></figure>

### The recursive version and the cost

Interviewers often expect the same choices written as recursion. Call the function once to skip a number, and once to take it. It builds the same subsets and costs the same.

Each subset is written out in full. There are 2^n of them, each with up to `n` numbers. So the time is O(n × 2^n). The answer itself takes O(n × 2^n) space. No method can beat that, because the output alone is that large.
