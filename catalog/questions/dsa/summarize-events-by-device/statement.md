You are given two lists of the same length, `device_ids` and `timestamps`. Event `i` came from device `device_ids[i]` at time `timestamps[i]`. A larger timestamp is later. The events are not always in time order.

<figure data-figure="question"></figure>

Return one summary for each device that has at least one event. A summary is a string in the form `<device> <latest> <count>`, with single spaces between the three parts:

- `<device>` is the device id.
- `<latest>` is the largest timestamp of that device's events.
- `<count>` is how many events that device has. Events with the same timestamp all count.

Return the summaries in any order. Do not change either input list.

## Constraints

- `1 <= device_ids.length <= 10^5`
- `timestamps.length` equals `device_ids.length`.
- Each device id is 1 to 8 letters or digits. Uppercase and lowercase differ, so `A` and `a` are two devices.
- `0 <= timestamps[i] <= 10^9`
