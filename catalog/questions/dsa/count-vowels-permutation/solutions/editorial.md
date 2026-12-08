## Build and check every string

Try every string of length `n` over the five vowels, and count the ones where each letter may follow the letter before it. That gives the right answer for small `n`. But there are 5ⁿ strings, so the work grows exponentially. For `n = 40` or more it is hopeless. The space is O(n) for one string at a time.

## Count strings by their last vowel

The rule for what comes next depends only on the last letter. So you do not need to remember the whole string, only how many valid strings of the current length end in each vowel.

Let `a`, `e`, `i`, `o` and `u` be those counts. A string ending in `a` can only be extended from `e`, `i` or `u`, which gives the new `a` count. Working out who may come before each vowel gives:

- a: from e, i, u
- e: from a, i
- i: from e, o
- o: from i
- u: from i, o

Start with one string of length 1 for each vowel, so every count is 1. Each extra letter applies these five sums at once, then reduce them modulo 1000000007. The answer is the sum of the five counts.

Walkthrough with `n = 3`. Length 2 has counts a = 3, e = 2, i = 2, o = 1, u = 2. Then:

- a = e + i + u = 2 + 2 + 2 = 6
- e = a + i = 3 + 2 = 5
- i = e + o = 2 + 1 = 3
- o = i = 2
- u = i + o = 2 + 1 = 3

The total is 6 + 5 + 3 + 2 + 3 = 19. Each step does a fixed amount of work, so the time is O(n), and only the five counts are kept, so the space is O(1).
