def count_tested_devices(battery_percentages: list[int]) -> int:
    tests_run = 0
    for device, battery in enumerate(battery_percentages):
        # Each earlier test took one percent, until the battery was empty.
        remaining = battery - tests_run
        if remaining > 0:
            tests_run += 1
    return tests_run
