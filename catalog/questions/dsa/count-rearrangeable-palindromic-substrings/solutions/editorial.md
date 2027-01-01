## Check each start and extend

Trying every order of every substring would take forever. We need a quick way to tell whether some order works.

A palindrome mirrors itself, so equal letters go in pairs, one on each side. Only the middle place has no mirror. So a letter that appears an odd number of times leaves one copy over, and that copy needs the middle.

<figure data-figure="middle-place"></figure>

So the letters can form a palindrome exactly when at most one of them is odd. From here on, we call a letter odd when it appears an odd number of times.

Now fix a start and take in one letter at a time. Each new letter flips between odd and even. The picture below does this for every start of `abbc`. Watch the first row: `ab` fails, then the second `b` makes `abb` count.

<figure data-figure="every-substring"></figure>

The code keeps one bit for each letter in a single number, set to 1 when the letter is odd. `odd & (odd - 1)` removes the lowest 1. If nothing is left, at most one letter was odd.

No substring is skipped, so the count is right. But 5,000 letters have about 12.5 million substrings, and each takes a step. That is O(n²) time and O(1) space. Ten times the text takes a hundred times as long.

## Prefix parity masks with a count

Most of that work is repeated, because each start reads the same letters again. Read the text once instead, and remember which letters are odd so far.

Call the letters read so far a front. The front `abbc` has `a` and `c` odd. Now look at the substring `bbc`. Before it comes only the front `a`. The picture below takes that shorter front away.

<figure data-figure="shared-front"></figure>

A letter that is odd in both fronts appears an even number of times between them. So does one that is even in both. That leaves only the letters that changed: the odd letters of a substring are the ones where its two fronts differ.

So a substring ending here works when the front before it has one of these sets of odd letters:

- **The same set as now:** no letter is odd in between.
- **A set one letter apart:** exactly that letter is odd in between, and it takes the middle place.

With 26 letters, that is one set plus 26 others. We need only how many times each came up, never where. So keep the counts in a hash map, a table that finds a set's count in one step.

For each letter, flip its bit, add up those 27 counts, then count the current set. In the picture below, orange marks the odd letters of each front, and blue is the front now. Compare the blue row with each row above it. If they differ in one letter or none, that row's cell turns green.

<figure data-figure="running-letters"></figure>

Watch the last letter. The set `a` came up twice before, so one lookup settles both `bbc` and `c`. The table shows only sets of `a`, `b` and `c`. The code flips the other 23 letters too, but those sets never came up here.

One bit for each letter is called a parity mask, where parity means odd or even. Flipping a bit is an XOR, so this is a prefix XOR, counted with a hash map.

### Why nothing is missed

Every substring has one end and one front before it. When we reach the end, that front is already in the table. It starts with the empty front counted once, for substrings that start at the first letter. Leave that out, and the text `q` returns 0, not 1.

All 26 letters need a flip. Stop one short, and `xyz` returns 2, not 3: the lone `z` is never counted.

Look up first, then count the current set. The other order pairs each front with itself, which counts an empty substring at every letter.

### Cost

Each letter costs 27 lookups, whatever the length, so this is O(n) time. The table gains at most one set for each letter, so it takes O(n) space.
