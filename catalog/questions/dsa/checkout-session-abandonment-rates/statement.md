A checkout flow has steps numbered 0, 1, and so on up to `flow_length - 1`. A session is one visit by a shopper. It can skip steps, including the first ones.

You get a log of events. Event `i` says that session `session_ids[i]` reached step `steps[i]`. A session can log the same step more than once, and the events come in no particular order.

<figure data-figure="question"></figure>

A session that logged a step has reached it, and it counts once at that step however often it logged it. For each pair of neighbouring steps `i` and `i + 1`, the rate is `1000 * reached(i + 1) / reached(i)`, rounded down. Here `reached(i)` is the number of different sessions that reached step `i`. If no session reached step `i`, the rate is 0.

Return the list of these rates in step order. It has `flow_length - 1` values. A rate can be above 1000, because sessions can skip steps.

## Constraints

- `1 <= len(session_ids) == len(steps) <= 10^5`
- `0 <= session_ids[i] <= 10^9`
- `2 <= flow_length <= 10`
- `0 <= steps[i] < flow_length`
