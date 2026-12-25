## Build and check every string

Checking one string is easy: look at each letter and the one after it. The trouble is how many strings there are.

The simplest way is to try them all. Build every string of `n` vowels, and count the ones where every letter may follow the one before it.

The picture below does this for `n = 2`, one first letter at a time. Watch how the green cells follow the rules from the statement.

<figure data-figure="every-pair"></figure>

It is correct, because every string is tried once. But each extra letter makes five times as many strings. There are 25 for length 2, and 9,765,625 for length 10. Each check reads up to `n` letters, so this takes O(5ⁿ · n) time. It keeps one string at a time, which is O(n) space.

## Count strings by their last vowel

Say you have all the allowed strings of one length, and want to add a letter. What do you need to know about each string? Only its last letter, because the rules look at nothing else.

So keep the strings in five groups, one for each last letter. The rules say what may come after a letter. Here we need them the other way round: what may come just before it? An a may follow e, i or u. The picture below builds the strings that end in a from those three groups.

<figure data-figure="add-a"></figure>

Two strings from each group gave six new ones. We never had to read the strings, only count them. So throw the strings away and keep five counts. At length 1, each count is 1. For each extra letter, a vowel's new count is the sum of the old counts of the letters that may come before it.

The picture below runs this for `n = 4`. It is the grid from before, with counts in place of the green strings. Watch the blue column add up to the new count for a.

<figure data-figure="five-counts"></figure>

This is dynamic programming: each length is worked out from the length before it.

### Why it is correct

Take any allowed string that ends in a, and remove that a. What is left is an allowed string one letter shorter, ending in e, i or u. It was counted once, in exactly one of those groups. So the sum misses nothing and counts nothing twice. The other vowels work the same way. At the end, every string has one last letter, so the five counts add up to the answer.

The counts grow fast, so take each sum modulo 1000000007. The remainder of a sum depends only on the remainders of its parts, so the final remainder is right.

Three slips break it:

- **Writing over counts still being read.** If `a` changes first, the sum for `e` reads the new `a`. For `n = 2` that already gives a wrong answer. Work out all five sums, then replace the counts.
- **Forgetting the last remainder.** The five counts are each below the modulus, but their sum may not be. Length 31 shows it.
- **Adding in 32 bits.** Three counts near a billion pass the largest 32-bit integer. Use a 64-bit type in C++ and Java.

### Cost

Each extra letter costs five short sums, whatever `n` is. So the time is O(n). Only the five counts are kept, so the space is O(1).
