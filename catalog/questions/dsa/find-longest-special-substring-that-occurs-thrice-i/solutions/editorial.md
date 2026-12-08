## Check every piece

Look at every substring of the string. Skip any that mixes letters, and skip any piece already counted. For each new piece made of one letter, count every place it starts, overlapping starts included. The answer is the longest piece found at least three times, or -1 if there is none.

This is correct, and at fifty letters it runs fast enough. It checks about 1,300 substrings, and each one is counted with a scan. The work is O(n^3) at worst, and it repeats counts that the next approach does once.

## Count the copies in each stretch of one letter

Cut the string into stretches of one repeated letter. A stretch of length `r` holds `r - k + 1` copies of a piece made of `k` copies of its letter. Overlaps are included, so five a's hold three copies of `aaa`. Add these counts for each letter and each length. Then the answer is the largest length whose total reaches three. The work is O(n) time and O(n) space.

Take the first example, `bbbxbbb`. Its stretches are `bbb`, `x` and `bbb`. Each `bbb` stretch adds these counts for `b`:

- length 1: 3 copies each, 6 in all
- length 2: 2 copies each, 4 in all
- length 3: 1 copy each, 2 in all

The letter `x` only reaches a count of one. The largest length with a total of at least three is 2, so the answer is 2.

Counting only the whole stretch misses the copies inside it, and counting without overlap misses the copies that share a letter.
