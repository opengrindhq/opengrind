def convert_time(current: str, correct: str) -> int:
    # Wrong on purpose: drops the colon and subtracts, as if an hour had 100 minutes.
    gap = int(correct.replace(":", "")) - int(current.replace(":", ""))
    operations = 0
    for step in (60, 15, 5, 1):
        operations += gap // step
        gap %= step
    return operations
