def magnet_equilibria(positions: list[int]) -> list[float]:
    # Wrong on purpose: four rounds leave a range 1/16 of the gap wide, far wider than the error allowed.
    result = []
    pushes = ["?"] * len(positions)
    rounds = 4
    for i in range(len(positions) - 1):
        start, end = positions[i], positions[i + 1]
        lo, hi = float(start), float(end)
        for attempt in range(1, rounds + 1):
            mid = (lo + hi) / 2
            pushes = [round(1 / abs(mid - p), 2) for p in positions]
            left = round(sum(pushes[:i + 1]), 2)
            right = round(sum(pushes[i + 1:]), 2)
            if left > right:
                out_from, out_to = lo, mid
                lo = mid
            else:
                out_from, out_to = mid, hi
                hi = mid
        result.append((lo + hi) / 2)
    return result
