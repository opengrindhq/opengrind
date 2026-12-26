def slowest_key(release_times: list[int], keys_pressed: str) -> str:
    best_key = keys_pressed[0]
    max_duration = release_times[0]
    for i in range(1, len(release_times)):
        start = release_times[i - 1]
        dur = release_times[i] - start
        ch = keys_pressed[i]
        if dur > max_duration or (dur == max_duration and ch > best_key):
            max_duration = dur
            best_key = ch
    return best_key
