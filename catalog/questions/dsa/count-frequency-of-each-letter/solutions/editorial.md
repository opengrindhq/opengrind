## Scan the string once for each letter

Take the letters in order, from `a` to `z`. For each one, count its appearances in the string and write the count into the answer. That is 26 passes over the string, so O(26n) time for a string of length n, and O(1) extra space apart from the answer.

It is correct and simple. It just reads the string more times than it needs to.

## One pass, a counter for each letter

Keep 26 counters, all starting at 0. Walk the string once. For each character, its offset from `a` gives its counter: `a` is 0, `b` is 1, up to `z` at 25. Add one to that counter.

When the walk ends, every counter holds the count of its letter, including the letters that never appeared, which stay at 0. Return the 26 counters as the list, in order.

Take `mississippi` as the walk-through. The offsets are 8 for i, 12 for m, 15 for p and 18 for s. Each `i` adds one to counter 8, so it ends at 4. Each `s` adds one to counter 18 and ends at 4. The two `p` characters bring counter 15 to 2, and the single `m` brings counter 12 to 1. Every other counter stays at 0, and the answer is `[0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 1, 0, 0, 2, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0]`.

The string is read once, so the time is O(n). The counters are a fixed 26 numbers, so the extra space is O(1).
