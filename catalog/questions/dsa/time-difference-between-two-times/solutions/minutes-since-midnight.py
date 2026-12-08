def time_difference(times: str) -> float:
    start_text, end_text = times.split('-')
    diff = (to_minutes(end_text) - to_minutes(start_text)) % 1440
    return diff / 60


def to_minutes(text: str) -> int:
    clock = text[:-2]
    hour_text, minute_text = clock.split(':')
    hour = int(hour_text) % 12
    if text.endswith('pm'):
        hour += 12
    return hour * 60 + int(minute_text)
