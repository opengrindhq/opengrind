## Sort every fraction

The list is in order, but the fractions it makes are not. 3/11 is smaller than 1/3, even though its top is bigger.

The simplest way is to build them all. Put each value over every later value, sort the fractions by value, and read place `k`. The picture below does this on the fourth example.

<figure data-figure="sort-all"></figure>

It is correct. But `n` values make `n(n - 1) / 2` fractions, about half a million for 1,000 values. Storing them takes O(n²) space and sorting them takes O(n² log n) time, all to read one.

Don't build only the fractions with 1 on top. In `numerator-two-wins` there are three of those, and `k` is 5.

## Stop when the count is k

Turn the question round. Instead of asking which fraction is in place `k`, guess a value and ask how many fractions are at most that value. Suppose the count is exactly `k`. Then those fractions fill places 1 to `k`, and the largest of them is the answer.

### Counting without looking at every fraction

Take one top at a time. A bigger value underneath makes the fraction smaller. So find the first later value that is small enough, and everything after it counts too.

The next top is bigger, so its fractions are bigger. A value underneath that was too small for the last top is too small for this one as well. So the search for the next top starts where the last one stopped. The picture below counts for one guess. Watch the grey cells: nobody looks at them.

<figure data-figure="one-guess"></figure>

These are two pointers, one for the top and one for the value underneath. Both only move right, so one count takes O(n) time.

### Choosing the next guess

That guess took the fractions to be evenly spread, and it missed. But a count that misses still helps. A bigger guess never counts fewer fractions, so one count settles a whole side of the guess.

- If the count is above `k`, the answer is below the guess.
- If the count is below `k`, the answer is above the guess.

Every fraction is between 0 and 1. So keep a range from `lo` to `hi`, and always guess the middle. The picture below runs this on the same example.

<figure data-figure="close-in"></figure>

Halving a range of possible values like this is called binary search on the answer.

### Why it always stops

No two fractions are equal, so there is a gap between place `k` and the next place. Any guess inside that gap counts exactly `k`. Two different fractions are at least 1 / 30,000² apart, and about 30 halvings make the range narrower than that. So a guess lands in the gap within about 30 rounds.

That is O(n) time for each round and O(1) space.

## Search on the value

The last approach depends on a count of exactly `k`. If two fractions could be equal, as 2/4 and 1/2 are, the count could jump past `k` and the loop would never end.

This version doesn't need an exact count. It runs the same search for a fixed 100 rounds. A count of `k` or more moves `hi` down to `mid`, and a smaller count moves `lo` up.

It is safe because `hi` always counts at least `k` fractions and `lo` always counts fewer. So the answer is above `lo` and at most `hi` in every round. Once the range is too narrow for two fractions, the only one inside it is the answer. That makes it the largest fraction at most `hi`, and one last count at `hi` finds it.

About 30 rounds are enough for any list within the limits, and 100 leaves plenty to spare. Too few rounds go wrong. In `close-values`, five rounds leave four fractions in the range, and the largest of them is 2/997. The answer is 1/997.

Each round is one count, so the time is O(n) per round for a fixed number of rounds. Only a few numbers are kept, so space is O(1).
