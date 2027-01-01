## Write down every value, then sort

The strings can't be compared as they are. `"cat7"` is longer than `"090"`, yet `"090"` is worth more. Each string has to be turned into a number first, and there are two rules for that.

So ask one thing of each string: does it contain a letter? If it does, its value is its length. If it doesn't, its value is the number it spells.

Write all the values in a list, sort the list, and return the last one. The picture below does this on the first example. Watch which column each value lands in.

<figure data-figure="sorted-list"></figure>

The list ends up as 4, 12, 90, 1. Sorted, its last number is 90.

Turning `n` strings into values reads at most `L` characters each, where `L` is the longest length. Sorting adds O(n log n), so the time is O(n × L + n log n). The list takes O(n) space. Both extras are wasted: we put every value in order, and then use only one.

## Value each string once

A string's value depends on that string alone. So once we have a value, we compare it with the best so far and forget the smaller one. No list is needed.

The two rules fit in one read of the string as well. Start `value` at 0 and go character by character:

- **A digit** goes on the end of the number: `value × 10 + digit`.
- **A letter** settles it. The value is the string's length, and we stop reading.

If the string ends with no letter found, `value` already holds the number it spells.

The picture below reads the first example. The upper grid shows the character being read, and the lower one shows `value` after it. Watch `"cat7"` stop at its first letter, and watch the leading 0 of `"090"` leave `value` at 0.

<figure data-figure="one-pass"></figure>

The first example never has a letter after a digit. The picture below reads `"98765a"`, where the letter comes last.

<figure data-figure="late-letter"></figure>

### Why it's correct

Every string gets exactly the value the rules give it. A letter anywhere, first or last, leads to the length. Without one, every digit has been read in order, so `value` is the full number. The best is compared with each of these values, so it ends as the largest.

The near-miss is to keep the number built before the letter. On `["98765a", "12"]` that returns 98765, but `"98765a"` is worth only 6 and the answer is 12.

Starting the best at 0 is safe, because no value is below 0. When every string is zeros, as in `["000", "0", "00"]`, the answer really is 0.

Most languages can also test and convert a string with built-in calls. That is fine to use, and costs the same.

### Cost

Each character is read at most once, so the time is O(n × L). With 100 strings of up to 9 characters, that is at most 900 characters. Only the current value and the best are stored, so the space is O(1).
