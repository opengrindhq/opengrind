## Compare every start and length

An echo can start at any letter, and its copies can be any length. The same echo can also turn up twice.

The simplest way is to try them all. Call the length of one copy the half. For each half and each start, cut out two pieces side by side and compare them. If they are equal, put the echo in a set, which keeps equal texts once. The answer is the size of the set.

The picture below runs this on the fourth example, `aaabab`. Watch the second step: an echo is found, but the set doesn't grow.

<figure data-figure="every-start"></figure>

It is correct, because no start and no half is skipped. The last start matters. On `xabab`, a loop that stops one start early never sees `abab`, which ends on the last letter.

The cost is in comparing whole pieces. A text of 2,000 letters has a million cells, and the pieces hold up to 1,000 letters each. That is O(n³) time. The set holds at most one text for each cell, so O(n³) is a safe bound on the space.

## Scan matching runs with hashes

Move one start to the right, and the two new pieces are almost the old ones. Brute force compares all their letters again.

Compare single letters instead. Fix the half, and match each letter with the one half places later. If that many letters in a row match, the first copy is written again right after itself. That is an echo.

So keep a count of matches in a row. A match adds one, and a mismatch sets it back to zero. When the count is at least the half, an echo is there. Watch the count reach 2 in the row for half 2.

<figure data-figure="in-a-row"></figure>

### Why nothing is missed

An echo and a run of matches are the same thing. Every letter of the first copy equals the letter half places on, so an echo always makes that many matches in a row. The other way round, that many matches spell the same piece twice.

Two slips break it. Keep the count across a mismatch, and `aaabab` returns 3, because `aaba` is counted. Clear it after each echo, and `bananas` returns 1. It finds `anan`, then misses `nana` one letter later.

### One number for each echo

Finding an echo is now cheap, but putting its text in the set still copies every letter. Give each echo a number instead.

Think of reading digits. To get 73 from 5273, take away 52 × 100. The front was multiplied by 10 once for each digit after it, so we know what to subtract. Letters work the same way, with 131 in place of 10.

First store the number for every front of the text. Then any echo's number is one subtraction. The picture below does it for the three echoes found.

<figure data-figure="one-number"></figure>

This is a rolling hash, built from prefixes. The numbers would grow huge, so they wrap round at a fixed prime. Two different echoes could then share a number. The code wraps at two different primes and stores both results as one. A clash is then very unlikely, though not impossible.

### Cost

There are about n halves, and each letter takes one step for each half. That is O(n²) time: about 1.5 million comparisons for 2,000 letters.

The prefix numbers take O(n) space. The set holds at most one number for each cell, so O(n²) is a safe bound. The real count is far smaller, because a text of n letters never has more than 2n different echoes.
