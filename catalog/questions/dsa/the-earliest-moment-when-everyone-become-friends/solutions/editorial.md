## Rebuild the groups after each log

A log links two people, but the question is about everyone at once. Late friendships may add nothing, and one person may stay alone until the very end.

So think in groups. A group is a set of people linked by friendships so far, directly or through others. At the start each person is alone, so there are `n` groups. Everyone is acquainted when one group is left.

The simplest method follows from that. Sort the logs by time. After each log, forget the groups and merge again, from the first log up to this one. The first log that leaves one group gives the answer. If no log does, the answer is -1.

The picture below runs this on the fourth example. Watch the grid: each rebuild reads every earlier log again.

<figure data-figure="rebuild"></figure>

It is correct, because it checks the whole group at every time a friendship forms. Between two logs nothing changes, so no other time can be the answer.

But it repeats itself. Five rebuilds here read 15 logs. The largest test where someone is left out has 4,851 logs, and the rebuilds read about 12 million. Each read also climbs up to `n` parents to find a group. For `L` logs, that is O(n × L²) time at worst. The sorted logs and the parents take O(n + L) space.

## Merge groups in time order

Each rebuild throws away groups that were still right. Friendships never end, so a group never splits. **Keep the groups, and count them: a log between two groups leaves one fewer, and a log inside one group changes nothing.** The log that brings the count to 1 is the answer.

### Telling groups apart quickly

For each log we ask one question: are its two people in the same group? Give each person a parent, someone in the same group. A person who is their own parent is a root, and the root names the group.

- **Two different roots:** two groups. Point one root at the other, and take 1 off the count.
- **The same root:** one group. Leave the count alone.

This structure is called union-find. The picture below runs the whole pass on the same example. Watch the log at time 11: people 0 and 3 become friends, but the count stays at 2.

<figure data-figure="merge"></figure>

### Why it is the earliest time

The logs are read in time order, and the count never goes up. Before the log at 14 there were still two groups, so at every earlier time somebody was cut off. If the logs run out with more than one group, some people were never linked, and the answer is -1.

Two shortcuts look right and fail:

- **Counting logs.** Joining `n` people takes `n - 1` merges, but not every log is a merge. On `redundant-friendship`, returning the time of log number `n - 1` gives 3. The answer is 9.
- **Skipping the sort.** On `logs-out-of-order`, reading the logs as given returns 1. The answer is 4.

### Cost

Sorting `L` logs takes O(L log L) time. Each log then costs two walks up to a root. On the way, the code points each person it passes at their grandparent, which keeps later walks short. So the sort is the slowest part. With one step per person to set up, the total is O(n + L log L) time. The sorted logs and the parents take O(n + L) space.
