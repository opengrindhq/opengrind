def min_platforms(arrival: list[int], departure: list[int]) -> int:
    best = 0
    for t in arrival:
        present = sum(1 for a, d in zip(arrival, departure) if a <= t <= d)
        best = max(best, present)
    return best
