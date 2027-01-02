def time_difference(times: str) -> float:
    start_text, end_text = times.split('-')
    start = to_minutes(start_text)
    end = to_minutes(end_text)
    gap = end - start
    # An end before the start is on the next day. The remainder adds that day.
    forward = gap % 1440
    return forward / 60


def to_minutes(text: str) -> int:
    clock = text[:-2]
    hour_text, minute_text = clock.split(':')
    # 12 begins each half of the day, so it counts as 0.
    hour = int(hour_text) % 12
    if text.endswith('pm'):
        hour += 12
    total = hour * 60 + int(minute_text)
    return total
