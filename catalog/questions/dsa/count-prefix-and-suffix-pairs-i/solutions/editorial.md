## Two loops, two checks

A word can match at one end of another word and fail at the other. The two words can also sit far apart in the list. So a quick look at the list misses pairs, or counts too many.

The simplest way is brute force: try them all. Take each position `i` in turn, and go through every later position `j`. Then check two things:

1. Does the later word start with the earlier one?
2. Does the later word end with the earlier one?

If both are true, add one to the count.

The picture below runs this on `["ab", "abab", "ba", "aba"]`. The later word is drawn twice, once for each check. Watch the third step: `aba` passes the first check with `ab` and fails the second.

<figure data-figure="ends"></figure>

### Is there something faster?

Not that we need. A list of 50 words has 50 × 49 / 2 = 1,225 pairs of positions. Each has two checks of at most 10 letters, so the whole run compares at most 24,500 letters. That is almost no work for a computer. A cleverer method would save nothing you could notice, and it is easier to get wrong.

It is worth saying that in an interview. Read the limits first, and let them choose the method.

### Why it's correct

The inner loop starts at `i + 1`. So every pair of positions comes up exactly once, with the earlier word first, and no word meets itself. The two checks are the rule itself, so a pair is counted exactly when it should be.

Two cases look special, but the same two checks settle them:

- **The earlier word is longer.** It can't fit at either end, so both checks fail. In Python, Java and JavaScript the built-in checks simply say no. In C++ we compare the lengths first.
- **The two matches overlap.** `mm` starts `mmm` and also ends it, sharing the middle letter. Each check looks at its own end, so the overlap doesn't matter.

### Where near misses go wrong

**Checking only the start** counts too many. On `["ab", "abc"]`, `abc` starts with `ab`, so that version returns 1. But `abc` ends with `bc`, and the answer is 0.

**Comparing only neighbours** counts too few. The rule says earlier and later, not side by side. The picture below shows it on `["a", "b", "c", "a"]`: watch the corner cell, which is never checked.

<figure data-figure="next-only"></figure>

### Cost

For n words of at most L letters, there are about n² / 2 pairs of positions, and each costs up to 2L letter comparisons. So the time is O(n² × L). We keep only a count and the two words in hand, so the extra space is O(1).
