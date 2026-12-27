## Filter, group, sort

The log mixes every service together, and some of its calls are too old to count. We need one number for each service, and that number depends on all of its recent calls at once.

The direct way takes one service at a time. Scan the whole log for its recent calls, sort them, and read the 99th percentile. With 100,000 calls there can be 100,000 services, so that is up to 10 billion reads. Every scan rereads calls that belong to someone else.

But each call belongs to exactly one service. So one pass over the log can hand every call to its own service's list.

### Keep the last hour, one list for each service

Find the latest timestamp first and subtract 3600. That is the cutoff. A call counts only when its timestamp is above it.

Keep the lists in a hash map, which finds a list by its service's name. The picture below reads the fourth example's log, one call at a time. Watch the first two calls. They are the slowest in the log, and neither may count.

<figure data-figure="last-hour"></figure>

The second call is the trap. It came at exactly 400, one full hour before the latest call, so it is out. Testing with `>=` lets it in, and web wrongly takes first place.

### Turn each list into one number

A service's 99th percentile is the latency that at least 99% of its calls stay at or below. Sort its list, and that latency sits at rank `ceil(99 * m / 100)`.

In code, `(99 * m + 99) // 100` rounds up using whole numbers only. Lists count from 0, so rank `r` is at index `r - 1`.

<figure data-figure="percentile"></figure>

Every rank here is the last one. That is no accident. `99 * m / 100` is `m` minus one hundredth of `m`. Below 100 calls, that takes away less than one, and rounding up gives it back.

### Put the services in order

Now each service is one name and one number. Sort by the number, highest first, then by name. Keep the first `k`.

<figure data-figure="order"></figure>

### Where the last place is wrong

With 100 calls, `99 * m / 100` is exactly 99, and nothing is rounded up. The slowest call no longer decides. The picture below shows two such services, first read rightly and then one place too high.

<figure data-figure="one-too-high"></figure>

Reading index `(99 * m) // 100` looks right on every small example. It goes wrong when `m` is a multiple of 100, as in the test `floor-index-trap`. Always taking the largest latency fails that test too.

### Why it's correct

Every counted call lands in its own service's list, and no other call does. So each sorted list holds exactly the latencies the rule asks about, and the rank is the rule itself. The final sort compares by number and then by name, which is the order asked for.

### Cost

Finding the latest time and grouping take one pass each. Together the lists hold at most `n` latencies, so sorting them all costs O(n log n) time. There are at most `n` services to put in order, which costs no more than that. The lists take O(n) space.
