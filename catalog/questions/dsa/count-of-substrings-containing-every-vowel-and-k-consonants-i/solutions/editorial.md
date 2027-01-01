## Check every substring

A substring has to pass two tests. It needs all five vowels, and it needs exactly `k` consonants. The hard part is not testing one substring, but testing all of them without repeating the same reading.

The simplest way takes the rule as written. Pick a start and an end, and read the letters between them. Note which vowels appear and count the consonants. Add one when all five vowels are there and the consonants number `k`.

The picture below does this on `aeiouxabe` with `k = 1`. The grid has a cell for every substring: its row is the start, its column the end. The number in a cell is how many letters we read to check it. Each step checks one row.

<figure data-figure="from-scratch"></figure>

No substring is skipped, so the answer, 3, is right. But look at one row. Each cell reads everything the cell before it read, plus one letter. That makes 165 letter reads for a word of 9 letters. The Python code goes over them twice, once for each count.

There are about n² / 2 substrings, and each costs up to n reads, so the time is O(n³). For 250 letters that is about 2.6 million reads. The space is O(1).

## Extend from every start

Moving one cell to the right adds one letter to the substring. So the counts can be kept and updated, not worked out again.

Fix a start. Begin with no vowels seen and no consonants, then take in one letter at a time:

1. A vowel joins the set of vowels seen. A consonant adds one to the count.
2. If there are now more than `k` consonants, stop and go to the next start.
3. If all five vowels are seen and there are exactly `k` consonants, add one.

Step 2 is safe because the count never goes down. A longer substring from the same start still holds every consonant we have counted. So once there are too many, none of the longer ones can count.

The picture below runs this on the same word. Watch the cells on the right that stay white: nobody had to check them.

<figure data-figure="extend"></figure>

The same grid now costs one letter read for each blue, green or red cell, 39 in all.

### Why nothing is missed

Every start gets its own walk. A walk checks each end in turn, and leaves out only the ends that come after too many consonants. So every substring that could count is checked once.

### Two easy slips

**Moving on after the first match.** A longer substring can count too, when only vowels are added. In `aaeeiioouu` with `k = 0`, a walk that stops at its first match returns 2. The answer is 4.

**Counting at least `k`.** Without the stop, and with "at least" in the check, `aeiouxb` with `k = 1` gives 2. The second one, the whole word, holds two consonants.

### Cost

There are n starts, and each walk reads at most n letters, so the time is O(n²). For 250 letters that is at most 31,375 reads. The set holds at most five vowels, so the space is O(1).

For much longer words this is too slow. A sliding window does it in O(n): it counts substrings with at least `k` consonants, then takes away those with at least `k + 1`.
