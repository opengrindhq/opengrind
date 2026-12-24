## Build every stretch and compare

A word can grow in many places, and by many sizes. We don't know which choice leads to `s`.

The simplest way is to try them all. Each run of the word keeps its own size, or takes any larger size of three or more. Pick a size for every run, build the string, and compare it with `s`. A string longer than `s` can't match, so we stop at the length of `s`.

The picture below does this for the word `ab`, which has only two runs. Each line picks a size for one run.

<figure data-figure="every-stretch"></figure>

This is correct, because every legal string is built. But the choices for one run multiply the choices for the next. If `n` is the length of `s`, that can reach O(2ⁿ) strings, each up to `n` letters long. So the time is O(2ⁿ · n) for each word. The space is O(n² + m), for the strings on the way down and the word's `m` letters.

## Walk the word and s together

Most of those strings were hopeless from their first run. `ab` with one `a` can't become `aaabb`, whatever size `b` takes.

Growing never adds a new run, removes one, or changes their order. So the word's first run can only become the first run of `s`, the second only the second, and so on. **Each pair of runs can be checked on its own,** and there is no need to build anything.

What makes one pair match? The letters must be the same. Then only the two sizes matter. The picture below fills in the answer for every pair of sizes up to five.

<figure data-figure="size-rule"></figure>

So the sizes match if they are equal, or if the run in `s` has three or more letters and the word's run is shorter.

Now walk both strings together. Keep one position in each, at the start of the current run. Measure both runs, compare them, and move past both. Moving a position through each string like this is called two pointers. The picture below checks three words this way. Watch which pairs turn red.

<figure data-figure="walk"></figure>

### Why both must end together

The walk stops as soon as one string is used up. That isn't enough to count the word. The other string may still have letters, and those have no partner. The picture below shows it with `s = mooon`.

<figure data-figure="both-end"></figure>

`moo` never grows an `n`, and `moony` can't lose its `y`. A version without this last check counts both, and returns 3 where the answer is 1.

### Why it's correct

If every pair matches and both strings end together, grow each short run to the size in `s`. Every such run ends with three or more letters, so each step is legal and the word becomes `s`. If some pair fails, no step can repair it, because no other run can take its place.

### Cost

Each position only moves forward. A word of `m` letters takes O(n + m) time. We store a few positions and sizes, so the extra space is O(1).
