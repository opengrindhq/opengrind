## Split at each root and check both sides

We are given the listing but not the tree. So we have to work out where each side begins.

The first number is the root. The smaller numbers come next, as its left side. The first bigger number starts the right side, and everything after it must be bigger than the root too. If a smaller one turns up there, the answer is `false`.

One split is not enough, because each side is a listing with a root of its own. So we split each side in the same way. A side also gets a range: a number on the left of 7 and on the right of 3 must be between 3 and 7.

The picture below runs this on the fourth example. Every column shaded blue must be lower than the green root, and every one shaded orange higher.

<figure data-figure="split"></figure>

This is correct, but it reads the same numbers again and again. In a falling list like `[5, 4, 3, 2, 1]`, taking off the root leaves a piece only one shorter. For 10,000 numbers that is about 50 million reads in each scan: O(n²) time. The pieces waiting take O(n) space.

## One pass with a stack and a floor

Read the list once, and ask where each number must go in the tree. A smaller number goes into a left side. A bigger one starts a right side, and then the left side before it is over.

So call a number open while its left side can still grow, and closed once a bigger number has come. The picture below places the numbers one at a time. Watch what happens to 5 when 6 arrives.

<figure data-figure="placing"></figure>

**Nothing smaller than a closed number can come later.** So we don't need the tree. We only need the largest closed number, which we call the floor. A number below the floor means `false`.

To know which numbers close, keep the open ones on a stack. Each new number joins only after every smaller one is taken off, so the smallest is always on top. This is called a monotonic stack. The last number taken off is the new floor.

The picture below runs the code on the same list. The shaded ground is what the floor rules out.

<figure data-figure="floor"></figure>

### Why it is correct

A number below the floor belongs in a left side that is already over, so `false` is right.

If no number falls below the floor, each one has a place. The first number is the root. A number that closes others goes on the right of the last one closed. Any other number goes on the left of the top. Building the tree this way lists its nodes in exactly the given order, so `true` is right.

### Two easy mistakes

**Taking off only one number.** An `if` in place of the `while` leaves the floor too low. On `[4, 1, 6, 3]`, the 6 must close both 1 and 4. Closing only 1 lets the 3 through.

**Never moving the floor.** On `[5, 2, 6, 1]`, the 6 closes 5, so the 1 is too late. Without a floor, the code returns `true` for every list.

### Cost

One number may close many others. But each number goes on the stack once and comes off at most once, so the time is O(n). In a falling list nothing closes, so the stack holds every number: O(n) space.
