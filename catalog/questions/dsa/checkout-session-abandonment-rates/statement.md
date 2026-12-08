A checkout flow has steps numbered 0, 1, and so on up to `flow_length - 1`. A session may log any steps, and it can skip some.

You get a log of events. Event `i` says that session `session_ids[i]` reached step `steps[i]`. A session can log the same step more than once, and the events come in no particular order.

For each step, count the distinct sessions that reached it. For each pair of neighbouring steps `i` and `i + 1`, the conversion rate is the number of sessions that reached step `i + 1`, divided by the number that reached step `i`, in per mille (parts per thousand) and rounded down: `1000 * reached(i + 1) / reached(i)`. If no session reached step `i`, that rate is 0.

Return the list of these rates in step order. It has `flow_length - 1` values.

## Constraints

- `1 <= len(session_ids) == len(steps) <= 10^5`
- `0 <= session_ids[i] <= 10^9`
- `2 <= flow_length <= 10`
- `0 <= steps[i] < flow_length`
