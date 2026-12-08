def convert_time(current: str, correct: str) -> int:
    def minutes(clock: str) -> int:
        return int(clock[:2]) * 60 + int(clock[3:])

    gap = minutes(correct) - minutes(current)
    operations = 0
    for step in (60, 15, 5, 1):
        operations += gap // step
        gap %= step
    return operations
