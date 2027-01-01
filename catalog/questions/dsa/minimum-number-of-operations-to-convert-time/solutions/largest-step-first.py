def convert_time(current: str, correct: str) -> int:
    def minutes(clock: str) -> int:
        return int(clock[:2]) * 60 + int(clock[3:])

    gap = minutes(correct) - minutes(current)
    left = gap
    operations = 0
    for step in (60, 15, 5, 1):
        count = left // step  # as many of this size as fit
        operations += count
        left %= step  # less than one step of this size remains
    return operations
