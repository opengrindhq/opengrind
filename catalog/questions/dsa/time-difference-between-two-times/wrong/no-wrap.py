def time_difference(times: str) -> float:
    # Wrong on purpose: an end time earlier on the clock gives a negative span instead of a day later.
    start_text, end_text = times.split('-')
    return (to_minutes(end_text) - to_minutes(start_text)) / 60


def to_minutes(text: str) -> int:
    hour_text, minute_text = text[:-2].split(':')
    hour = int(hour_text) % 12
    if text.endswith('pm'):
        hour += 12
    return hour * 60 + int(minute_text)
