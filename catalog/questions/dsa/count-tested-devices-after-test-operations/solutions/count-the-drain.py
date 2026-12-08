def count_tested_devices(battery_percentages: list[int]) -> int:
    tests_run = 0
    for battery in battery_percentages:
        # Every earlier test lowered this device by one.
        if battery - tests_run > 0:
            tests_run += 1
    return tests_run
