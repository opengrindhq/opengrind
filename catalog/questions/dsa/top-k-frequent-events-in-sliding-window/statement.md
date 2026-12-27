A stream of events is given as two lists. Event `i` happened at `times[i]`, in seconds, and its name is `names[i]`. The events are in time order, so times never go down. Several events can share a time or a name.

Look only at the last minute. An event is in it when its time is greater than the last event's time minus 60. An event exactly 60 seconds older than the last one is out.

Return the three names that appear most often in the last minute, the most frequent first. If two names appear equally often, the one that comes first in code point order goes first. That is alphabetical order, but with capital letters before lowercase ones. If the last minute has fewer than three different names, return all of them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= names.length == times.length <= 10^5`
- `0 <= times[i] <= 10^9`
- `times[i] <= times[i + 1]`
- `1 <= names[i].length <= 10`
- Names can hold spaces and accented letters. They use only characters from the Basic Multilingual Plane (no emoji), so code point order and UTF-16 order agree.
