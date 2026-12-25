## Count how many are at least each candidate

Each number may have 100 digits, so in most languages we can't turn it into an integer. We have to tell which of two strings is the larger number by looking at the strings.

Two checks are enough. If the lengths differ, the longer string is larger, because there are no leading zeros. If the lengths are equal, the first digit that differs decides, exactly as it does in text order. The next part shows why.

With that comparison, the simplest plan is to try every number as the answer. For each candidate, count the entries that are at least as large, the candidate included. If the count is `k` or more, then place `k` holds this number or something larger. So the answer is the largest candidate whose count reaches `k`.

The picture below runs this on the fourth example, with `k = 3`. Watch the counts: 120 and 37 stand too high, and 9's count of 5 is enough, but 34 is larger and is enough too.

<figure data-figure="count-each"></figure>

Counting "at least as large", not "larger", is what gives each copy its own place.

The cost is in the repeated work. Every candidate is compared with every entry, and one comparison reads up to `L` digits, the longest length. That is O(n² · L) time. For 10,000 numbers it means 100 million comparisons, which is too slow. A running count needs only O(1) space; the Python version lists the entries it counts, which takes O(n).

## Sort by length, then by text

One order of the whole list answers the question for every `k` at once. The list only has to be sorted by value, and the strings compare as text by default.

Text order goes wrong here. It reads from the left and puts 9 above 120, because 9 beats 1. But those two digits don't mean the same thing: one counts ones, the other counts hundreds. The picture below lines the digits up by place instead.

<figure data-figure="by-place"></figure>

So length decides first, and text decides between equal lengths. Give each string a key with those two parts and sort by it, largest first. A rule handed to a sort like this is called a custom comparator, or a sort key. The picture below builds the key of each string, then sorts once.

<figure data-figure="sort-keys"></figure>

Place `k` counts from 1 and list positions count from 0, so the answer is `ordered[k - 1]`.

### Why it's correct

A longer string starts with a digit that is at least 1, in a place the shorter one doesn't reach. That digit alone is worth more than the whole shorter number. With equal lengths, each position is the same place in both numbers, so the first digit that differs decides. The sort keeps every copy, so equal numbers fill places next to each other.

Both parts of the key are needed:

- With text alone, `["9", "10", "100"]` and `k = 2` gives 100, but the answer is 10.
- With length alone, `["21", "12", "30", "5"]` and `k = 2` can give 12, because equal lengths are left as they came. The answer is 21.

### Cost

A sort makes about `n log n` comparisons, and each reads up to `L` digits. That is O(n log n · L) time. The sorted copy takes O(n) space when it holds references to the strings. In C++ it copies the strings too, so it takes O(n · L).
