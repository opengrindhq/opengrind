## Recount after every number

One ranking is easy: count every number, sort, and keep the first `k`. The hard part is that we need a new ranking after every single arrival, and there can be 100,000 of them.

The simplest way is to start again each time. When a number arrives, count everything received so far. Sort the different values by count, most first, with ties going to the smaller value. Report the first `k`.

The picture below runs this on eight numbers with `k = 3`. Each report fills one row with the numbers it had to read. Watch how much of each row is orange, which means it was read before.

<figure data-figure="recount"></figure>

Every report is right, because it is counted from the full stream. But the last of 100,000 reports reads 100,000 numbers, and all the reports together read about 5 billion. With a sort for each report, that is O(n² log n) time in the worst case. The space is O(n) for the counts.

## Move the value that changed

When one number arrives, only that number's count changes. Every other count is the same as before, so the other numbers are still in the right order. We have one number to place, not a whole list to sort.

So keep two things between arrivals:

- a hash map from each number to its count, for every number seen so far;
- the current list of at most `k` numbers, in order.

For each arrival, add one to its count and take it out of the list if it is there. Then walk down from first place. Pass each number that still ranks ahead: it has a higher count, or the same count and a smaller value. Put the new number where the walk stops, and cut the list back to `k`.

The picture below runs this on the same eight numbers. Compare the list before and after each arrival. The blue numbers may slide down a place, but they never swap with each other.

<figure data-figure="move"></figure>

The 9 shows why every count is kept. Its first arrival is too low for the list. The count of 1 stays in the map, so its next arrival makes 2 and takes first place.

### Why dropping a number is safe

A number off the list ranks behind everyone on it. Counts never fall, so the listed numbers can't sink below it. The only way back is for that number to arrive again. Then we look up its saved count and place it like any other.

### The shortcut that fails

It is tempting to leave a number alone when it is already on the list. The picture below tries that on `nums = [3, 4, 4]` with `k = 2`, the test `tie-trap`.

<figure data-figure="stuck"></figure>

The second 4 should take first place. A number on the list can still climb, so it has to be placed again on every arrival.

### Cost

Each arrival passes at most `k` numbers on the list, and moving or cutting costs no more than that. That is O(n k) time. With `k` at most 10, it is about a million steps instead of 5 billion.

The map holds one count for each different number, so the space is O(d) for `d` different numbers. The reports themselves take up to `n × k` more.

A heap of size `k` is the usual tool for finding the top `k` once. Here each report must be in order, and a heap would need sorting every time. A short sorted list is simpler and already in order.
