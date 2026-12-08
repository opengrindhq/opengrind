def min_max_distance(positions: list[int], k: int) -> float:
    # Wrong on purpose: put each new station in the middle of the widest gap, one at a time.
    gaps = [b - a for a, b in zip(positions, positions[1:])]
    for _ in range(k):
        widest = max(range(len(gaps)), key=lambda i: gaps[i])
        half = gaps[widest] / 2
        gaps[widest] = half
        gaps.append(half)
    return max(gaps)
