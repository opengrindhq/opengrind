def find_delayed_arrival_time(arrival_time, delayed_time):
    # Wrong on purpose: the clock wraps only when the total is more than 24, so exactly 24 stays 24.
    total = arrival_time + delayed_time
    if total > 24:
        total -= 24
    return total
