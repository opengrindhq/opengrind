Each event in a list has a device id and a timestamp. Event `i` came from device `device_ids[i]` at time `timestamps[i]`.

Return one summary for each device that appears in the events. A summary is a string in the form `<deviceId> <latest> <count>`, with single spaces between the three parts. `<latest>` is the largest timestamp that device has, and `<count>` is how many events it has. Return the summaries in any order.

Do not change either input list. The tests check only the returned summaries, not whether the inputs were changed.

## Constraints

- `1 <= device_ids.length <= 10^5`
- `timestamps.length` equals `device_ids.length`
- Each device id is 1 to 8 letters or digits, and is case-sensitive.
- `0 <= timestamps[i] <= 10^9`
