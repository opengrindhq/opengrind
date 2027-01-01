def count_tested_devices(battery_percentages: list[int]) -> int:
    left = list(battery_percentages)
    tested = 0
    for device in range(len(left)):
        if left[device] > 0:
            tested += 1
            # The test drains every later device, and none goes below zero.
            for later in range(device + 1, len(left)):
                left[later] = max(0, left[later] - 1)
    return tested
