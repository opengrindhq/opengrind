## Sort, then slide a window

The elements we want can be scattered anywhere in the list. Trying every subsequence is hopeless: `n` elements have 2ⁿ of them, and each extra element doubles the count.

But a harmonious subsequence holds exactly two different values, some `x` and `x + 1`. A third value would put the largest and smallest more than 1 apart. We are asked only for a length, so the order of the list doesn't matter either.

So sort a copy. All the copies of `x` and `x + 1` now sit side by side, in one stretch. A sliding window, a stretch of the list whose two ends only move right, can find every such stretch.

The picture below takes in one value at a time as the window's right end. The spread is the last value minus the first. Watch for the spread to become 1: only then does the length count.

<figure data-figure="window"></figure>

### Why nothing is missed

A value leaves only when it is more than 1 below the newest one. Later values are at least as large, so it can't join any of them. When the last copy of `x + 1` comes in, the window therefore still holds every copy of `x` and `x + 1`.

The check for a spread of exactly 1 matters. Without it, `nums = [7, 7, 7]` gives 3, but equal values are not harmonious and the answer is 0.

### Cost

Sorting takes O(n log n) time. Each end of the window then moves right at most `n` times, which is O(n). The sorted copy takes O(n) space.

## Tally each value and pair it with the next

Sorting only brought equal values together so we could measure how many there are. We can count them directly.

Walk the list once and keep a hash map, a table that finds a value's count in one step. The picture below draws each count as a row of boxes.

<figure data-figure="tally"></figure>

A harmonious subsequence made from `x` and `x + 1` can keep every copy of both. Its best length is the two counts added together. So each value asks the map one question: is `x + 1` there, and how many copies does it have?

The next picture asks that for every value. Watch the tinted elements in the list: they are the subsequence that this pair gives.

<figure data-figure="join"></figure>

### Why it is correct

Every harmonious subsequence has a smaller value `x`, and its pair is tried when `x` has its turn. Looking up only is enough, because the pair below belongs to the value below. The values can come in any order.

The lookup must check that `x + 1` exists. A value with no partner gives no answer, however many copies it has.

Two shortcuts fail here:

- **Trusting the most common value.** In `nums = [1, 1, 1, 5, 5, 6, 6]`, the value 1 has the most copies but no partner. The best pair is 5 and 6, with 4 elements.
- **Adding both neighbours at once.** Taking `x - 1`, `x` and `x + 1` together makes the spread 2. On `nums = [1, 1, 2, 2, 3, 3]` that gives 6, but the answer is 4.

### Cost

One pass counts the list, and one pass visits each different value. Each lookup takes constant time on average, so the whole thing is O(n) time. The map holds at most one entry for each element, which is O(n) space.
