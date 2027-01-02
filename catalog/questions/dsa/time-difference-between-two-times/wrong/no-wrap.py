def time_difference(times: str) -> float:
    start_text, end_text = times.split('-')
    start = to_minutes(start_text)
    end = to_minutes(end_text)
    # Wrong on purpose: an end before the start gives a negative gap, not the time on the next day.
    gap = end - start
    return gap / 60


def to_minutes(text: str) -> int:
    clock = text[:-2]
    hour_text, minute_text = clock.split(':')
    hour = int(hour_text) % 12
    if text.endswith('pm'):
        hour += 12
    total = hour * 60 + int(minute_text)
    return total
