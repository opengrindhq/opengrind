## Read the list again for each manager

One manager's requests can sit anywhere in the list. Some managers have nothing pending, and they still need a line in the answer.

Start with the plain way. Collect the different names from all the requests and put them in alphabetical order. Then, for each name, read the whole list and count that manager's pending requests.

The picture below does this for the six requests in the question's picture.

<figure data-figure="reread"></figure>

This is correct. Every name in the list gets a line, because the names come from all the requests, not only the pending ones. Each line counts that manager's pending requests and no others.

But each name costs a reading of the whole list. With `n` requests and `m` different managers, that is O(n × m) time. If 100,000 requests all had different managers, we would look at 10 billion of them. The names take O(m) space.

## Count once per manager

Look at the readings again. Each one passes every request and uses only those of one manager. Yet each request already says whose it is. So read the list once, and let each request change its own manager's count.

### The tempting version

It feels natural to skip the requests that are not pending, since they add nothing. The picture below tries that on the test `zero-pending-manager`. Watch the counts: who never gets one?

<figure data-figure="only-pending"></figure>

Ana's requests are both approved, so nothing ever records her name. A request tells us two things: that its manager exists, and whether to add to the count. Skipping it loses the first one.

### Every request gives its manager a count

So no request is skipped. The first time a name appears, it gets a count of 0. Then a pending request adds 1, and any other adds 0. The picture below reads the same six requests as before. Watch what happens when Raj first appears.

<figure data-figure="one-reading"></figure>

The counts live in a hash map, which finds the number stored for a name in about one step. At the end, sort the names and write each one with its count.

### Why it is correct

After each step, two things hold for the requests read so far. Every manager among them has a count, and that count is the number of their pending requests. The next request changes only its own manager's count, so both stay true. After the last request, they hold for the whole list.

A hash map does not keep names in alphabetical order, so the sort is needed. Without it, the test `unsorted-names` comes back with `zed` first.

### Cost

Reading the list is O(n), with one quick update for each request. Sorting `m` names takes O(m log m). Together that is O(n + m log m) time. The counts take O(m) space.

The C++ and Java code use a sorted map, which keeps its names in order all the time. There is no sort at the end, but each update takes O(log m) steps, so the time is O(n log m). Both are fast enough here.
