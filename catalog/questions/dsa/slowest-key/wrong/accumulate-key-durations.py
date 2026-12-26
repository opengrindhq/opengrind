def slowest_key(release_times: list[int], keys_pressed: str) -> str:
    from collections import defaultdict
    totals = defaultdict(int)
    totals[keys_pressed[0]] += release_times[0]
    for i in range(1, len(release_times)):
        start = release_times[i - 1]
        dur = release_times[i] - start
        totals[keys_pressed[i]] += dur

    best_key = ""
    max_total = -1
    for ch, tot in totals.items():
        if tot > max_total or (tot == max_total and ch > best_key):
            max_total = tot
            best_key = ch
    return best_key
