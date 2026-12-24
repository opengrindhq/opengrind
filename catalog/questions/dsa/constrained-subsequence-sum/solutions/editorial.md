## Scan the window each step

Sometimes a negative number is worth taking, because it is the only way across to a bigger one. How do you know when?

Ask a smaller question at each position: what is the largest sum of a pick that ends exactly here? Call it the best sum of that position.

Such a pick is the number itself, plus the best sum of some earlier position at most `k` back. Or it starts fresh, with nothing before it. So for position `i`:

`best[i] = nums[i] + max(0, largest best[j] in reach)`

The 0 is the fresh start. A negative sum is never worth carrying.

Building each answer from saved earlier ones like this is called dynamic programming. The picture below fills in the best sums of the fourth example. Watch what the 4 carries.

<figure data-figure="scan"></figure>

The best pick must end somewhere, so the answer is the largest best sum, not the last one. Here the last is 4, but the answer is 6.

It is correct, because each step tries every earlier pick in reach. But 100,000 numbers with `k` just as large take about 5 billion reads. That is O(n × k) time and O(n) space. The addition is quick. Finding the largest sum in reach is the slow part.

## Keep the window's sums in a heap

A max-heap keeps its largest item on top. So put each best sum in one, with its position, and read the top instead of scanning.

The top may be more than `k` positions back. Check its position first, and throw it away if it is out of reach. An old sum deeper in the heap does no harm, because only the top is read.

<figure data-figure="heap"></figure>

Each sum goes in once and comes out at most once, and each move costs O(log n). That is O(n log n) time and O(n) space.

Look at the last step. The heap still holds the -7 from position 0, which was useless as soon as the 5 came after it.

## Monotonic deque of positions

**Once a newer position has a best sum at least as large, the older one will never be carried again.** The older one goes out of reach first. So any later position that can reach it can reach the newer one too.

So drop those older sums the moment they are beaten. The ones left go down in value, from oldest to newest. The front is always the largest, and the one we carry.

We add and drop at the back, and let the front go when it is out of reach. A list open at both ends is a deque. One kept in falling order like this is called a monotonic deque.

The picture below fills in the same best sums. Watch the 2: it waits behind the 5, then takes over when the 5 is too far back.

<figure data-figure="deque"></figure>

### Why nothing is missed

A sum leaves the deque for one of two reasons. It is out of reach for good, or a newer sum is at least as large. Neither kind is needed again, so the largest sum in reach is always at the front.

The front must go at the right moment. On `nums = [-7, 5, -3, -6, -4, 4, -2]` with `k = 3`, letting it stay one step too long joins 5 straight to 4. That returns 9, but the answer is 6.

The fresh start matters too. On `nums = [-5, 10]` with `k = 1`, always carrying the front returns 5, but the answer is 10.

### Cost

One step may drop many sums. But each position goes in once and comes out at most once, so all the drops together are at most `n`. That is O(n) time, however large `k` is. The best sums take O(n) space.
