def magnet_equilibria(positions: list[int]) -> list[float]:
    result = []
    n = len(positions)
    for i in range(n - 1):
        lo, hi = float(positions[i]), float(positions[i + 1])
        for _ in range(50):
            mid = (lo + hi) / 2
            left = sum(1 / (mid - p) for p in positions[:i + 1])
            right = sum(1 / (p - mid) for p in positions[i + 1:])
            if left > right:
                lo = mid
            else:
                hi = mid
        result.append((lo + hi) / 2)
    return result
