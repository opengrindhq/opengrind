## Grow strings and skip repeated letters

Listing every subsequence is easy. The hard part is leaving out the ones with a repeated letter without building them all first.

The simplest plan does build them all. Keep or drop each position, in every possible way, and return the strings with no repeated letter. For `n` letters that is 2^n ways. On fifteen copies of the same letter it builds 32,767 strings, and only 15 of them count.

### Cut at the first repeat

Build a string one letter at a time instead. Suppose it holds an `e` and we add another `e`. No later letter can undo that repeat. So we skip the second `e`, and with it every longer string that would have started this way.

So keep a set of the letters in the current string. At each point, try every later letter:

1. If the letter is in the set, skip it.
2. If not, add it to the string and the set, and record the string.
3. Go on from the next position, then take the letter out of both.

Adding a choice, exploring it, then taking it back is called backtracking.

The picture below runs this on `eek`. The green letter in the word is the one the string holds, and the pointer shows the letter being tried. Watch the second `e`: it is skipped below the first `e`, but taken later on its own.

<figure data-figure="grow"></figure>

### Why it's correct

Each box in the tree stands for one set of positions. Letters are only added from later in the word, so only one path leads to each box. No set of positions comes up twice.

Nothing is lost either. A branch is cut only when its string already repeats a letter, and everything below it repeats that letter too.

The same text may still appear twice, and it should. In `eek`, the two answers `ek` keep different positions. That is why the answers go in a list. A set of strings would merge them.

### The letter that must come back out

A letter counts as used only while it is in the string. Step back without releasing it, and later branches skip letters they are free to take.

The picture below makes that slip on the same word. Watch the marks after the first branch ends: the string is empty, but the marks are still there.

<figure data-figure="never-released"></figure>

### Cost

The worst case is a string with no repeats. Nothing is cut, so there are 2^n - 1 answers, and copying one takes up to `n` steps. That is O(n × 2^n) time.

Repeats make it faster. On fifteen copies of one letter, the search tries a letter only 120 times.

Besides the answer, we keep the current string, the set of used letters and the open calls. Each holds at most `n` items, so the extra space is O(n).
