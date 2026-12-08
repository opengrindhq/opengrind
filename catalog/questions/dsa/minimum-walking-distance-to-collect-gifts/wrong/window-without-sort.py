def min_walking_distance(positions: list[int], k: int) -> int:
    # Wrong on purpose: the window follows the input order, without sorting.
    return min(max(positions[i:i + k]) - min(positions[i:i + k]) for i in range(len(positions) - k + 1))
