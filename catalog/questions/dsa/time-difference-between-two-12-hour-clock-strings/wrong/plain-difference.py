def to_minutes(clock: str) -> int:
    suffix = clock[-2:]
    hour_text, _, minute_text = clock[:-2].partition(':')
    minute = int(minute_text) if minute_text else 0
    hour = int(hour_text) % 12 + (12 if suffix == 'pm' else 0)
    total = hour * 60 + minute
    return total


def time_difference(first: str, second: str) -> str:
    start = to_minutes(first)
    finish = to_minutes(second)
    difference = finish - start
    # Wrong on purpose: drops the minus sign, so a second time earlier on the clock is measured backward.
    gap = abs(difference)
    hours = gap // 60
    minutes = gap % 60
    return f'{hours:02d}:{minutes:02d}'
