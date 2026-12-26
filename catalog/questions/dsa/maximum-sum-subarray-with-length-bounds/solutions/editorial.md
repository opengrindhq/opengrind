## Sum every run

The best run can begin on any day, and its length can be anything from `low` to `high`. A longer run is not always better, because a loss pulls the total down.

The simplest way is to try them all. Take each start day and each allowed length, add up the days, and keep the largest total. The picture below does this on `profit = [2, -1, 4, -3, 5]` with `low = 2` and `high = 3`.

<figure data-figure="every-run"></figure>

It is correct, because it checks every allowed run. But neighbouring runs share most of their days, and we add those days again each time. With 2,000 days and no real limits, that is about 1.3 billion additions. It takes O(n³) time. It needs O(1) extra space, apart from the short copy Python's slice makes.

## Compare running totals in range

We can get any run's total without adding its days again. First store the total of the first `k` days, for every `k` from 0 to `n`. These running totals are also called prefix sums.

A run's total is then the running total at its end, minus the one before its first day. In the picture below, watch the blue total while the orange one stays put.

<figure data-figure="pairs"></figure>

Each run now costs one subtraction, and there are at most about 2 million of them. That is O(n²) time and O(n) space, which fits the limits here. It still looks at each start again for up to `high - low + 1` ends.

## Running totals with a queue of starts

For one end, the orange total is fixed. So the best run begins at the allowed start with the smallest running total. When the end moves one day right, the allowed starts move one day right too. We want their smallest total without reading them all again.

Two kinds of start never need another look.

- **Beaten.** A newer start arrives, and its total is no bigger. It also stays allowed longer. So the older start can never do better again.
- **Too old.** Its run would now have more than `high` days. Every later end makes that run longer still.

Keep the other starts in a queue that is open at both ends. Beaten starts leave from the back, and starts that are too old leave from the front. In the picture below, watch which runs are never read.

<figure data-figure="queue"></figure>

### Why the front is always right

After the beaten starts leave, the totals in the queue rise from front to back. After the starts that are too old leave, every start in the queue is allowed. So the front is the smallest allowed total, and one read settles that end. This is called a monotonic deque.

### When a limit is forgotten

Suppose we never drop starts that are too old. The front may then make a run of any length, which is the same as having no upper limit. The picture below shows a version with no upper limit, on `profit = [-1, 4, 4, 4, -1, -10]` with `low = 1` and `high = 2`.

<figure data-figure="no-upper"></figure>

The lower limit matters too. A start may join the queue only when it is `low` days before the end. On `profit = [10, -30, -30, 1]` with `low = 2` and `high = 3`, letting it join sooner returns 10, a single day. The answer is -20.

That answer also shows why the best can't begin at 0. It must begin with a real run, or below any possible total.

### Cost

Each start joins the queue once and leaves at most once. So all the steps together take O(n) time. The running totals and the queue take O(n) space.
