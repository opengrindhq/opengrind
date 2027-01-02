def largest_after_window_sort(order: list[int], window: int) -> list[int]:
    best = []
    for start in range(len(order) - window + 1):
        candidate = order[:start] + sorted(order[start:start + window]) + order[start + window:]
        # Walk to the first position where the two arrays differ.
        differs = 0
        while best and differs < len(order) - 1 and candidate[differs] == best[differs]:
            differs += 1
        if not best or candidate[differs] > best[differs]:
            best = candidate
    return best
