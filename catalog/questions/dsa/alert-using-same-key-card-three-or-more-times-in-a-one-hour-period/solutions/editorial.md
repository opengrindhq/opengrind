## Count the uses in the hour that starts at each use

An alert needs three uses by one worker within one hour. They can sit anywhere in the log, mixed with other workers' uses. And the hour can start at any minute, not only on the clock's hour.

But we don't have to try every minute. If three uses fit in one hour, the earliest of them starts an hour that holds all three. So try the hour that starts at each entry. Read the whole log, and count that worker's uses inside it.

The picture below runs this on the first example. Watch the band. Only the hour that starts at ada's earliest use holds all three.

<figure data-figure="each-hour"></figure>

This is correct, but every entry reads the whole log. That is O(n²) time. With 100,000 entries it is ten billion comparisons, far too slow. Most of them are wasted on other workers or on uses hours away. The minutes and the alerted names take O(n) space.

## Group by name, sort, and check three neighbours

Other workers' uses never matter, so give each worker a list. Turn each time into one number, the minutes since midnight: hours × 60 + minutes. Subtracting two of these gives the real time between two uses.

Then sort each list. We call the third number minus the first the span. The next picture does this on the same log. Watch 465 move into place when ada's list is sorted.

<figure data-figure="by-worker"></figure>

ada had exactly three uses. With more, which three should we measure? Only three neighbours in the sorted list, as the picture below shows.

<figure data-figure="neighbours"></figure>

So check the first three, move on by one, and stop at the first span of at most 60. Moving a group of fixed size along a list like this is called a **sliding window**.

### Why nothing is missed

Take any three uses that fit in one hour, and look at the earliest. Its next two neighbours are no later than the other two uses. So those three neighbours fit in the hour too, and we check them. The other way round, three neighbours that fit are three uses in one hour. That is exactly what sets off an alert.

A worker with one or two uses has no three neighbours, so the loop never runs. The log covers one day, so no hour runs past midnight.

### The traps

**Forgetting to sort, or measuring to the second use.** Either one gives eve a false alert in the second example. The picture below shows the right check: eve misses by one minute.

<figure data-figure="check"></figure>

**Leaving out the exact hour.** A span of 60 still counts. Testing for less than 60 fails on `trap-exactly-one-hour`.

**Reading the time as one number.** A new hour then adds 100, not 60. The picture shows it on `trap-minutes-not-digits`.

<figure data-figure="digits"></figure>

**Returning names in the order found.** In the third example omar is found first, but the answer starts with ivy. Sort the names before returning them.

### Cost

Sorting all the lists takes O(n log n) time, and so does sorting the names. The check looks at each use once as the start of three neighbours, which is O(n). The total is O(n log n) time. The lists hold one number for each entry, so the space is O(n).
