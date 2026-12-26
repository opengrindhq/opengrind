## Remove the first repeat and restart

Call a letter a repeat when it equals the letter right before it. Removing one repeat is easy. The question is how to be sure none is left.

The direct way is to look again after every removal. Read from the front, remove the first repeat, and call the function on the shorter string. When a call finds no repeat, its string is the answer.

The picture below runs it on `mississippi`. Watch how much of the string each call reads again.

<figure data-figure="one-per-call"></figure>

Every call removes a letter or stops, so the calls end, and they end only when no repeat is left. Stopping after the first removal is the near miss: on `aabbcc` it returns `abbcc`.

With `n` letters there can be `n - 1` removals. Each one builds a new string of up to `n` letters, so the time is O(n²). Every waiting call still holds its own string, so the space is O(n²) too. For 1,000 equal letters, that is about 500,000 letters copied.

## Walk once and keep

Looking again is wasted work. We can tell which letters will be left before removing any. The picture below shows why.

<figure data-figure="first-of-each-run"></figure>

The first letter of each run stays, and everything else in the run goes. So each letter needs one test: does it equal the letter right before it in the original string? If it does, skip it. If not, keep it.

A small recursive function, `walk`, does this. It settles the letter at position `i`, then calls itself for `i + 1`. When `i` passes the last letter, it returns. The picture below steps through every call.

<figure data-figure="one-walk"></figure>

The letter i is kept four times in `mississippi`. A letter may come back later, as long as another letter stands in between.

### Why it's correct

`walk` skips a letter exactly when it equals the one before it. In a run, that is true of every letter but the first. It doesn't matter that the letter before may have been skipped as well, because it is the same letter. Two neighbours in the output are the first letters of two runs side by side, so they always differ.

The very first letter has nothing before it. The code keeps it without a comparison, which also covers a string of one letter.

### The near miss

Some similar questions remove both letters of an equal pair. Here one of them must stay. The picture below runs that mistake on `aabb`.

<figure data-figure="pairs-gone"></figure>

It is easy to miss in testing, because a run of three still leaves one letter. Try a run of two or four.

### Cost

Each call does one comparison and at most one append, and there are `n + 1` calls. That is O(n) time. The kept letters and the waiting calls take O(n) space. At 1,000 letters the calls go about 1,000 deep, close to Python's usual limit, so the Python code raises that limit first.

A plain loop makes the same comparisons without the waiting calls. This question asks for recursion, but it is worth saying in an interview.
