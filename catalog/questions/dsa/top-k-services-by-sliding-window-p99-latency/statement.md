You are given a log of service calls, in time order. Entry `i` happened at `timestamps[i]` seconds, was handled by the service `services[i]`, and took `latencies[i]` milliseconds.

The window ends at the latest timestamp, `T = max(timestamps)`. An entry is in the window when its timestamp is greater than `T - 3600`, so an entry exactly an hour old is out.

For each service with at least one entry in the window, take its window latencies, sort them, and let `m` be how many there are. Its 99th percentile is the value at rank `r = ceil(99 * m / 100)` in that sorted list, counting ranks from 1.

Return the names of the top `k` services by 99th percentile, highest first. Ties are broken by service name, in ascending alphabetical order. If fewer than `k` services have entries in the window, return all of them.

## Constraints

- `1 <= n <= 10^5`, where `n` is the number of entries; the three lists all have length `n`.
- `0 <= timestamps[i] <= 10^9`, and `timestamps` is sorted in non-decreasing order.
- Each service name is 1 to 10 lowercase English letters.
- `0 <= latencies[i] <= 10^6`.
- `1 <= k <= 1000`.
