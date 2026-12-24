## Check every pair

We want a total close to the limit, but never on it or over it. Big numbers get us close, and they also push us over. Looking at one number alone doesn't tell us its best partner.

The simplest way is to add every pair. Keep a total if it is below `k` and beats the best so far. Start the best at `-1`, so a list where nothing fits returns `-1` with no extra code.

The picture below walks `nums = [14, 3, 1, 9, 2]` with `k = 12`. The grid has one cell for every pair: a number from the row, and a later one from the column. Watch how each total settles only its own cell.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. A list of 100 numbers has 4,950 pairs, so it is also fast enough here. But the time is O(n²), so a list ten times longer takes about a hundred times the work. The space is O(1). We would like one total to settle many pairs.

## Sort, then walk inward from both ends

Sort the list, and one total tells you about a whole group of pairs.

Add the smallest number and the largest. There are two cases:

- **Below the limit:** the small number already has its largest partner. Any other partner gives a total no bigger. Keep this total if it beats the best. The small number is finished, so move `lo` up.
- **At or above the limit:** the large number already has its smallest partner. Any other partner gives a total no smaller, so none fits. The large number is finished, so move `hi` down.

Repeat with the numbers left until the ends meet. Walking two ends toward each other like this is called two pointers.

The picture below runs this on the same list. Watch a total that fits cross out the rest of its row, and one that doesn't cross out the rest of its column. Checking every pair took ten totals. Here four are enough.

<figure data-figure="walk-in"></figure>

### Why nothing is missed

Each step gives up one number, and only when its other pairs can't help. They are either no bigger than a total we just compared with the best, or too big to count. So no better pair is ever thrown away.

### Two easy slips

Don't return the first total that fits. On `nums = [1, 2, 3, 10]` with `k = 8`, the first is 1 + 3 = 4, but 2 + 3 = 5 is better.

Don't return the last one either. A later total can fit and still be smaller, so compare each with the best. The picture below shows this on `nums = [1, 7, 3, 7, 2]` with `k = 9`. It also meets a total of exactly 9, which doesn't count.

<figure data-figure="smaller-later"></figure>

### Cost

Sorting takes O(n log n) time. The walk after it gives up one number per step, so it adds at most `n - 1` totals. The sort is the larger part, so the whole is O(n log n). The sorted copy of the list takes O(n) space.
