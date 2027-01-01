A row of `n` devices is tested in order, from the first to the last. Device `i` starts with `battery_percentages[i]` percent of battery.

Go through the devices from left to right. At each device:

- If its battery is above zero, the device is tested. Every device after it then loses 1 percent of battery, but no battery goes below zero.
- If its battery is zero, the device is skipped, and nothing changes.

Return the number of devices that get tested. It is 0 when every device starts at zero.

The picture shows the batteries of the first example, with each device's position under it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`, where `n` is the number of devices
- `0 <= battery_percentages[i] <= 100`, and every value is an integer
