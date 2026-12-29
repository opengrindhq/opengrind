## Count the length-N prefixes

There are 26^N possible choices for `S`, far too many to try. We need to know which ones delete anything.

Look at one string and ask which `S` would cut it. `S` has exactly N letters, so it must be the string's own first N letters. A string shorter than N has no such letters, so no choice can touch it.

That leaves at most N useful choices, one for each string. We could score each by scanning all the strings again. That compares every choice with every string, up to N × N comparisons of up to N letters each. For 500 strings, that can reach 125 million letter checks.

The scanning isn't needed. **Every string that starts with `S` loses exactly N letters, no more and no fewer.** So the letters deleted are N times the number of matching strings. To compare choices, we only need to count.

Cut the first N letters from each long enough string, and count each prefix in a hash map. A hash map is a table that finds a key's value in one lookup. Here the key is the prefix and the value is its count.

The picture below walks the fourth example, where N is 7. Purple marks the letters some `S` could delete from this step's string, and blue the ones from earlier steps. Watch `teach`: it begins like `teacher`, but it is too short to be cut.

<figure data-figure="group"></figure>

Now each choice in the table has a known saving, its count times N. The most letters deleted means the fewest left. If two choices delete the same amount, the smaller string wins.

<figure data-figure="pick"></figure>

The strings have 49 letters in all. Choosing `bicycle` deletes 14, so the cost is 35.

### Why it's correct

Every choice that deletes anything is some string's first N letters, so it is in the table. Its saving is exact, because each match loses the same N letters. Picking the largest saving therefore gives the smallest cost.

A tie needs its own check. The table holds prefixes in no useful order, so the first one to reach the top count may not be the smallest. On `["mango", "melon", "apple", "apricot"]`, all four prefixes appear once. Returning the first seen gives `mang`, but the answer is `appl`.

If every string is shorter than N, the table is empty and every `S` deletes nothing. All choices tie, so the answer is the smallest string of N letters: `a` repeated N times.

### Cost

Each string is read once to cut and hash its prefix. Only strings at least N letters long put a prefix in the table, so comparing tied prefixes reads no more letters than the input holds. The time is O(total length), counting all the letters of the input. The table stores each prefix at most once, so it takes O(total length) space.
