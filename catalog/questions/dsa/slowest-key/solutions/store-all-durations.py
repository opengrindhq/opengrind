def slowest_key(release_times: list[int], keys_pressed: str) -> str:
    pairs = [(release_times[0], keys_pressed[0])]
    for i in range(1, len(release_times)):
        pairs.append((release_times[i] - release_times[i - 1], keys_pressed[i]))
    pairs.sort(key=lambda p: (p[0], p[1]), reverse=True)
    return pairs[0][1]
