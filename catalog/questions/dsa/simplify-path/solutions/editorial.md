## Copy the list of names on every step

Most of a path is easy: go down into each name. The hard part is `..`, because it cancels a name that came earlier. In `/a/./b/../../c/`, the second `..` cancels `a`, which stands four parts before it.

So first cut the path at its slashes, which gives a list of parts. Then read the parts in order, and keep the list of names from the root to where we are:

- An empty part or a single dot changes nothing. Empty parts come from repeated slashes, and from the slash at each end.
- A double dot leaves the last directory we went into, so the last name in the list goes.
- Anything else is a name. It goes at the end of the list.

At the end, join the names with slashes and put one slash in front.

The plainest way to write this builds a new list for each change. The picture below runs it on the third example. Watch the tinted boxes: each one is a name written into a new list.

<figure data-figure="new-lists"></figure>

The answer is right, but each change copies the whole list. A path of 3,000 characters can hold 1,500 names. Adding them one by one writes about 1.1 million names. That is O(n²) time for a path of `n` characters, and O(n) space for the list.

## Split the path and use a stack

Look at what changes from one list to the next. It is always the last name: one is added at the end, or one is removed from the end. The rest is copied for nothing.

So keep one list and change only its end. A list you add to and take from at one end is called a stack, and that end is its top.

The picture below runs this on the first example. Watch the crosses: each `..` is crossed out together with the name it cancels.

<figure data-figure="cancel"></figure>

### Why it is correct

After each part, the stack holds the names on the way from the root to where we are. To go up is to leave the deepest one. That is the last name we went into and haven't left, so it is on top.

It isn't always the last name in the path. The second `..` came after `b`, but `b` was already cancelled and off the stack. So `a` was on top.

### Two traps

**Going above the root.** An empty stack means we are at the root. A `..` there changes nothing, so check for an empty stack before you take a name off. The picture below runs `/../a`.

<figure data-figure="at-the-root"></figure>

**Names with dots in them.** Only a part that is exactly `..` goes up. `...` and `..x` are names. The picture below runs the second example with a version that only checks how a part starts. It loses two names it should keep.

<figure data-figure="starts-with-dots"></figure>

### Cost

Cutting the path reads each character once. Each name goes on the stack once and comes off at most once. Joining the names writes at most `n` characters. So this is O(n) time. The parts and the stack take O(n) space.
