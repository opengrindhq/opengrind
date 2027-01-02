## Check every string

The rule is easy to check on a finished string. The hard part is not writing so many strings that break it.

The simplest way writes them all anyway. Count from 0 to 2ⁿ − 1 and write each number with `n` binary digits. That gives every binary string of length `n` once. Keep a string if it has no `00` in it.

The picture below does this for length three. Watch the first two strings: both are lost at the same `00`, and both are still written to the end.

<figure data-figure="every-string"></figure>

This is correct, because every string is written and every string is checked. The cost is O(n · 2ⁿ) time. At length 18 that is 262,144 strings, and only 6,765 are good. The space is O(n) for the string being checked, plus the output.

## Extend the prefix, skipping a zero after a zero

Once a string has two zeros side by side, nothing added later can repair it. So stop there, before writing the rest.

Grow each string from the left, one character at a time. Before adding a character, look at the last one:

- A `1` is always safe to add.
- A `0` is safe if the string is empty or ends in a `1`.

The rule is about neighbours, so a new character can only clash with the one just before it. Nothing earlier matters.

The picture below grows the strings of length three. Watch the step where the string is a single `0`. Crossing out one box removes the two full strings under it, and neither is ever written.

<figure data-figure="grow"></figure>

Each call tries one choice, returns, then tries the other. This is called backtracking, and refusing a branch early is called pruning.

### Why nothing is missed

Take any good string and read it from the left. Each of its zeros is either first or comes after a `1`, so the search allowed every character of it. It is built once, by that one path.

Nothing bad gets in either. Two zeros side by side would need a `0` added after a `0`, and that never happens.

The empty string is the case to watch. "Add a `0` only after a `1`" sounds right, but it forbids a `0` at the start. For `n = 2` that version returns only `11` and `10`, and loses `01`.

### Cost

A `1` can always be added, so every string we start can be finished. There are no dead ends, and the work follows the size of the answer.

How many good strings are there? One that ends in `1` is any good string of length `n − 1` with a `1` added. One that ends in `0` must end in `10`, so it is any good string of length `n − 2` with `10` added. So each count is the sum of the two before it: 2, 3, 5, 8, 13. These are Fibonacci numbers.

Call the count F(n). Each string takes O(n) to write out, so the time is O(n · F(n)). Length 18 takes 17,709 calls, far fewer than the 262,144 strings of the first approach.

The calls go `n` deep. With one shared buffer, as in the C++ and Java code, that is O(n) space besides the output. The Python and JavaScript code gives each call its own copy, which is O(n²).
