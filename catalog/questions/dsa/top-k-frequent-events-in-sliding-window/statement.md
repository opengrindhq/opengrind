Each event in a stream has a time in seconds and a name. The events come in order, so the times never go down, and the last event has the latest time.

Look only at the last minute. An event is in that window when its time is greater than the latest time minus 60. Count how many events in the window have each name.

Return the three names with the highest counts, most frequent first. If two names have the same count, the one that comes first in code point order goes first, so capital letters come before lowercase ones. If the window holds fewer than three different names, return all of them.

## Constraints

- `1 <= names.length == times.length <= 10^5`
- `0 <= times[i] <= 10^9`
- `times[i] <= times[i + 1]`
- `1 <= names[i].length <= 10`
- Names use only characters from the Basic Multilingual Plane (no emoji), so code point order and UTF-16 order agree.
