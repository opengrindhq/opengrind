def find_delayed_arrival_time(arrival_time: int, delayed_time: int) -> int:
    total = arrival_time + delayed_time
    hour = total % 24
    return hour
