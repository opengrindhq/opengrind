## One pass with a map per device

With one device this is easy: count the events and remember the largest timestamp. Here the events of many devices are mixed together, and each device needs its own two numbers.

The simplest way handles one device at a time. Read the whole list, look only at that device's events, and write its summary. Then read the whole list again for the next device. That is correct, but every pass skips over all the other devices' events. With 100,000 events, each from its own device, it takes 10 billion reads. For `n` events and `d` devices, that is O(n × d) time.

Now look at a single event, device a at time 9. It can change only device a's summary. And it changes that summary in two small ways:

- The count goes up by one.
- The latest timestamp becomes 9 if 9 is larger than the latest so far.

Neither needs the older events. **So two numbers for each device, its latest timestamp and its count, are all we have to keep.** Then one pass over the list is enough.

Keep them where the device id leads straight to them. For each event, go to its device's numbers and update both. If the device is new, its latest is this timestamp and its count is 1.

The picture below runs this on the first example. Watch the crosses. A crossed timestamp can no longer be its device's latest, but its event stays in the count.

<figure data-figure="two-numbers"></figure>

A structure that goes straight from a key, here the device id, to what is stored for it is called a hash map. The code keeps two, `latest` and `count`. After the last event, it builds one string for each device.

### Why it is correct

Every event adds one to its own device's count and to no other, so each count is exact.

A timestamp loses its place as latest only to a larger one from the same device. The larger one beats it whatever comes later, so nothing is lost by forgetting it. What is left at the end is the device's largest.

### Traps

**Storing the last timestamp read.** The events are not always in time order, so the last one read can be older than one before it. The picture below runs that version on timestamps 9, 5 and 2.

<figure data-figure="last-read"></figure>

**Counting only when the latest changes.** An older event, or one with an equal timestamp, still counts. Two events at time 4 give `a 4 2`.

**Merging ids that differ only in case.** `A` and `a` are different devices, so use each id exactly as it is given.

**Treating 0 as missing.** A device whose only timestamp is 0 still needs a summary. Check whether the device is stored, not whether its latest is above 0.

### Cost

Each event costs one visit to its device's numbers, which takes constant time on average. Writing the strings takes one step for each device. So the time is O(n). The two maps hold one entry for each device, so the space is O(d). When every event comes from its own device, that is O(n).
