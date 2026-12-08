## Try every pair of devices

List each device by its row. For any two devices in different rows, look at the rows strictly between them. If none of those rows holds a device, the two devices form a beam. Count every such pair.

This is correct, and it follows the statement exactly. But a bank can hold 250,000 devices, which means billions of pairs. The work is O(devices² × rows) time. It is too slow at the limits.

## From each busy row, join the first busy row below

Ignore the rows with no devices for a moment. A busy row can only reach the nearest busy row below it. Any busier row further down has a busy row in between, which blocks the beam. So for each busy row, scan down to the first busy row, multiply the two counts, and stop.

This needs at most one scan per row, so O(rows²) time and O(rows) space. At 500 rows that is fast.

## Carry the last busy row's count down

The first approach showed that only neighbours among the busy rows matter. So walk the rows once, from top to bottom, and remember the device count of the last busy row. An empty row changes nothing: it never blocks a beam, and it adds no beams. When a row has devices, add its count times the remembered count, then remember its count instead.

On `["0110", "0000", "1100", "0010", "1011"]`, the counts are 2, 0, 2, 1, 3:

| Row | Devices | Remembered count before | Beams added |
|---|---|---|---|
| 0 | 2 | none | 0 |
| 1 | 0 | skipped | 0 |
| 2 | 2 | 2 | 2 × 2 = 4 |
| 3 | 1 | 2 | 2 × 1 = 2 |
| 4 | 3 | 1 | 1 × 3 = 3 |

The total is 9.

This reads each cell once: O(rows × columns) time and O(1) extra space.
