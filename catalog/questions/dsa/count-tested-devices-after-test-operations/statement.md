A row of `n` devices is tested in order, from the first to the last. Device `i` starts with `battery_percentages[i]` percent of battery.

Work through the devices from left to right. When the scan reaches a device:

- If its battery is above zero, it is tested. The test counts, and every device after it loses 1 percent of battery. No battery goes below zero.
- If its battery is zero, it is skipped with no test.

Return the number of devices that get tested.

## Constraints

- `1 <= n <= 100`, where `n` is the number of devices
- `0 <= battery_percentages[i] <= 100`
