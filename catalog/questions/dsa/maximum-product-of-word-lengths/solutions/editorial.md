## Compare every pair of words

Long words score well, but the two longest words may share a letter. A word's length doesn't tell us which words it can pair with.

So test every pair. For each one, build the set of letters in each word. If the two sets have no letter in common, multiply the lengths and keep the best score. Start the best at 0, so a list with no good pair returns 0.

The picture below runs this on the fourth example. Watch the two sets being built at every step.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 1,000 words make 499,500 pairs, and a test can read 2,000 letters. That is up to a billion letters read. The time is O(n² · L), where `L` is the length of the longest word. The space is O(1), since a set never holds more than 26 letters.

The waste is in the test. The set for `cab` is the same whichever word it is paired with, and we build it again each time.

## Store each word's letters as bits

There are only 26 letters. So all we need to know about a word's letters is 26 yes-or-no answers, and we can work them out once.

### Read each word once

Give every letter a flag, 1 if the word has it and 0 if not. The flags are the bits of one whole number: `a` is the lowest bit, `b` the next, and so on. A number used this way is called a bitmask. The picture below fills one row of flags for each word. Watch what happens to the second `e` of `fee`.

<figure data-figure="letter-flags"></figure>

### Test a pair in one step

Line up the rows of two words. A shared letter is a column with a 1 in both. The operation `&`, called bitwise AND, keeps exactly those ones, for all the columns at once. So the words share no letter exactly when the result is zero.

The picture below tests the same pairs as before. Watch the bottom row of flags.

<figure data-figure="pair-check"></figure>

### Why it's correct

The flags hold every letter of the word, so the new test always gives the same answer as comparing the sets. And we still test every pair, so the best one is not missed.

Three near-misses break it:

- Stopping at the first partner that fits. In the fourth example, `cab` fits `fee` for 9, but `feed` comes later and gives 12.
- Using XOR, written `^`, in place of `&`. XOR is zero only when two numbers are equal. On `["ab", "bc"]` it isn't zero, so the pair scores 4, though both words have a `b`.
- Multiplying the numbers of flags. `feed` has three different letters but its length is 4.

In C++ and JavaScript, write the brackets in `(a & b) == 0`. Without them, `b == 0` is worked out first.

### Cost

Reading the words once takes O(N) time, where `N` is the total number of letters. Then there are n(n − 1) / 2 pairs, and each test is one step. The total is O(n² + N). The numbers take O(n) space, one for each word.
