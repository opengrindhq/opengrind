def to_minutes(clock: str) -> int:
    suffix = clock[-2:]
    hour_text, _, minute_text = clock[:-2].partition(':')
    minute = int(minute_text) if minute_text else 0
    hour = int(hour_text) % 12 + (12 if suffix == 'pm' else 0)
    return hour * 60 + minute


def time_difference(first: str, second: str) -> str:
    # Wrong on purpose: takes the absolute gap and ignores that the second time may be earlier on the clock.
    gap = abs(to_minutes(second) - to_minutes(first))
    return f'{gap // 60:02d}:{gap % 60:02d}'
