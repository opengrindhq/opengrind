## Greedy passes over source

Think of the answer as a count of passes. Each pass starts at the front of `source` and walks it once, matching letters of `target` in order as far as it can. Whenever a letter lines up, the walk moves on to the next letter of `target`. When the walk reaches the end of `source`, the pass is over and counts as one piece. Start another pass until `target` is used up.

Why take as much as you can? A pass that stops early leaves more of `target` for later passes. Any plan for a longer leftover also works for a shorter one: just drop its first letters. So the greedy pass is never worse than any other.

If some letter of `target` never appears in `source`, no pass can ever match it. Check that first and return -1.

Each pass costs O(n) steps, where n is the length of `source`. Every pass matches at least one letter, so there are at most m passes, where m is the length of `target`. The time is O(n * m) and the space is O(1) beyond a set of letters. At these limits that is about a million steps, which is fast enough.

Take example 2, with `source = aab` and `target = aabab`:

- Pass 1 walks `aab`. The first `a` matches `target[0]`, the second `a` matches `target[1]`, and `b` matches `target[2]`. Two letters are left.
- Pass 2 walks `aab`. The first `a` matches `target[3]`, the second `a` has no match, and `b` matches `target[4]`.

The target is used up after 2 passes, so the answer is 2.
