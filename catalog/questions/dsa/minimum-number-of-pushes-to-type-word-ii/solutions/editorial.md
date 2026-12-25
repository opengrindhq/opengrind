## Sort the letter counts, give the busiest letters the cheapest presses

The keypad has room for every letter, but only eight places cost one press: the first place on each key. A word can use up to 26 different letters. So some letters must pay more, and we choose which.

### Hand out places as the letters come

The tempting way is to read the word and give each new letter the next free place. The first eight letters go first on a key, the next eight go second, and so on.

The picture below does this for `abcdefghiijjj`. Each column is a key and each row is a press cost. Watch where the last two letters land.

<figure data-figure="first-come"></figure>

The letters i and j are typed most, and they pay two presses every time. Letters typed once hold the cheap places. The total is 18, but 15 is possible.

### Biggest count first

A letter adds its count times the presses of its place. The key itself doesn't matter, and neither does the letter's name. So only two lists matter: the counts and the place costs.

The place costs are fixed: eight places at each number of presses. The biggest counts should meet the smallest costs. Four rows are enough for all 26 letters.

So count each letter, sort the counts from biggest to smallest, and hand out the places in that order. With ranks from 0, the count at rank `r` costs `r // 8 + 1` presses, where `//` drops the remainder.

The picture below fills the same keypad again, in a single step. Watch which counts are left for the two-press row.

<figure data-figure="biggest-first"></figure>

Letters that aren't in the word have a count of 0. They come last and add nothing.

Always serving the biggest need first like this is called a greedy method.

### Why no other layout is better

Take any layout where a letter with a smaller count has a cheaper place than one with a bigger count. Trade the two. The bigger count saves presses, and the smaller count pays back fewer. So the total drops.

Keep trading until no such pair is left. That is the sorted order, so nothing beats it. Letters with equal counts can go either way.

Two slips break this:

- **Sorting smallest first.** The rarest letters then take the cheap places. On `abcdefghijjjjjj`, j is typed 6 times and must cost one press, for a total of 17.
- **The wrong group size.** Keys 2 to 9 are eight keys, not seven. The word `abcdefgh` must cost 8.

### Cost

Counting reads each of the `n` letters once. Sorting always handles 26 counts, however long the word is, so its cost is fixed. That is O(n) time. The 26 counts are all we store, so it is O(1) space.
