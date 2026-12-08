## Count the letters and sweep

Start by counting how many copies of each letter the string holds. Then build the result in rounds. Each round has two sweeps:

- A climb: walk up from `a` to `z`, and take one copy of every letter that still has a count left.
- A descent: walk down from `z` to `a`, and do the same.

Stop when the result has as many characters as the input.

Take `bbdcca`. The counts are a 1, b 2, c 2 and d 1. The climb walks up and takes `a`, `b`, `c` and `d`, one each. That leaves b 1 and c 1. The descent walks down from the top: it meets `c` first, then `b`. The result is `abcdcb`, which has six characters, so the work is done.

Now `qwe`. Each letter has one copy. The climb takes `e`, `q` and `w`, and nothing is left for the descent.

The climb and the descent each cover the 26 letters. A round costs a fixed amount of work, and each round removes at least one character. So the total time is O(n), and the extra space is the 26 counts, which is O(1).

Sorting the letters first also works, but it costs O(n log n) and you still have to play out the rounds. The counts make each round a single walk over 26 letters.
