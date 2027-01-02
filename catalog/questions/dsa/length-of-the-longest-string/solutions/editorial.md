## Sort the lengths, take the last

The longest string can be anywhere in the list. Nothing about one string tells you about the next.

Only the lengths matter, so measure every string first. Then sort the lengths from smallest to largest. The last one is the largest, and that is the answer.

The picture below does this on the fourth example. Watch what happens to the other five lengths at the end.

<figure data-figure="sort-all"></figure>

Sort the lengths, not the strings. Sorting strings puts them in alphabetical order, where a short word can come last. On `best-inside`, with `"a"`, `"bbbbbbbb"` and `"cc"`, that slip ends on `"cc"` and returns 2. The answer is 8.

This is correct. But the sort finds a place for every length, and we read only one. For `n` strings that is O(n log n) time. The lists of lengths take O(n) space.

## Single scan keeping the longest length

We need the largest length, not the order of the rest. So read the strings once and remember one number: the best length so far, `best`. A string that isn't longer than `best` can't change the answer, so we can forget it at once.

Start `best` at 0. No length is below 0, so that start can never be too high.

The picture below runs this on the same six strings. Each column is as tall as its string is long. Watch the blue line: only a column taller than the line can move it.

<figure data-figure="scan"></figure>

The line moves twice, to 5 and then to 7. Two other strings of length 5 change nothing: `"zebra"` ties the line, and `"horse"` comes after it has risen. This pattern is called a running maximum.

### Why nothing is missed

After each step, `best` is the largest length among the strings read so far. A longer string replaces it, and any other leaves it alone. So after the last string, `best` is the largest length in the whole list.

Two slips break this. The first is to compare each string with the one just before it. Being longer than a neighbour doesn't make a string the longest. The picture below makes that mistake on the same strings.

<figure data-figure="beside-previous"></figure>

The second slip is to start `best` at 1. Most lists hide it. On `two-empty`, where both strings are empty, it returns 1, but the answer is 0.

### Cost

Each string is read once. Every one of our four languages stores a string's length with it, so reading the length takes constant time. That makes O(n) time for `n` strings. Only one length is kept from step to step, so it is O(1) space.
