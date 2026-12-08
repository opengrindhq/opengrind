def convert_time(current: str, correct: str) -> int:
    # Wrong on purpose: the 15-minute step is missing, so every 15 minutes is paid for in 5-minute steps.
    def minutes(clock: str) -> int:
        return int(clock[:2]) * 60 + int(clock[3:])

    gap = minutes(correct) - minutes(current)
    operations = 0
    for step in (60, 5, 1):
        operations += gap // step
        gap %= step
    return operations
