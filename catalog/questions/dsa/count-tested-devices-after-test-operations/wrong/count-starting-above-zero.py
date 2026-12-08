def count_tested_devices(battery_percentages: list[int]) -> int:
    # Wrong on purpose: counts devices that start with battery, and forgets the drain from earlier tests.
    return sum(1 for battery in battery_percentages if battery > 0)
