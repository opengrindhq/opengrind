def find_delayed_arrival_time(arrival_time: int, delayed_time: int) -> int:
    hour = arrival_time
    for passed in range(1, delayed_time + 1):
        hour += 1
        if hour == 24:
            hour = 0
    return hour
