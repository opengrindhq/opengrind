def min_walking_distance(positions: list[int], k: int) -> int:
    ordered = sorted(positions)
    return min(ordered[i] - ordered[i - k + 1] for i in range(k - 1, len(ordered)))
