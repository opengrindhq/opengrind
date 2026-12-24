## Try every pair of devices

A beam can jump over empty rows, but a single device anywhere in a row stops every beam that would cross it. So the next row down isn't always the right one to look at.

The simplest way is to test every pair. List the devices from the top row down. For two devices in different rows, look at the rows strictly between them. If all of those are empty, count one beam.

The picture below runs this on the first example. Watch which devices turn blue, and compare devices that share a row.

<figure data-figure="each-device"></figure>

It is correct, because it checks the rule for every pair. But a full bank holds 250,000 devices, which make about 31 billion pairs. The time is O(devices² × rows), and the space is O(devices + rows). That is far too slow.

## From each busy row, join the first busy row below

Call a row with at least one device a busy row. In the picture above, both devices in row 0 found the same two partners. That always happens: the rule only asks about rows, so devices in one row have the same partners.

Those partners are all in the first busy row below, because that row blocks anything lower. Each device above joins each device there. So the two rows share `count × counts[j]` beams, and there is no need to visit the pairs.

The picture below joins whole rows. Watch row 0 pass over the empty row 1, then stop at row 2.

<figure data-figure="row-below"></figure>

Treating the empty row as a wall is the usual mistake. On `["1", "0", "1"]`, multiplying only neighbouring rows returns 0, but the answer is 1. Joining every two busy rows is the opposite mistake. On `["1", "1", "1"]` it returns 3, but the middle row blocks one of those beams, so the answer is 2.

Counting the devices reads every cell once. Each search stops at the next busy row, so no two searches cover the same gap. The time is O(rows × columns), and the stored counts take O(rows) space.

## Carry the last busy row's count down

We can also look at each pair of rows from the lower one. When we reach a busy row, its beams from above all come from the last busy row before it. All we need from that row is its number of devices.

So go down the rows once and carry that one number, `previous`. A busy row adds `previous × count` beams, then its own count becomes `previous`. An empty row changes nothing.

The picture below keeps a line for each row. Watch the carried count pass through the empty row unchanged.

<figure data-figure="carry-down"></figure>

The gains are 4, 2 and 3, so the first example has 9 beams.

### Why nothing is missed

Every beam ends in some lower row, and we count it when we reach that row. Its other end must be in the last busy row above, since any busy row in between would block it. So each beam is counted exactly once.

The first busy row has nothing above it. Starting `previous` at 0 makes it add 0, with no special case. Setting `previous` back to 0 on an empty row would lose real beams: `["1", "0", "1"]` would return 0 again.

### Cost

Each cell is read once, so the time is O(rows × columns). Only the carried count and the total are kept, so the extra space is O(1). The largest answer, for a full 500 by 500 bank, is 124,750,000, which fits in a 32-bit integer.
