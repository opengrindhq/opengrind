def garbage_collection(garbage: list[str], travel: list[int]) -> int:
    # Wrong on purpose: every truck drives to the last house on the street, even when its kind ends earlier.
    end = len(garbage) - 1
    drive = [0] * len(garbage)
    for i, t in enumerate(travel):
        drive[i + 1] = drive[i] + t
    total = sum(len(house) for house in garbage)
    for kind in "MPG":
        if any(kind in house for house in garbage):
            total += drive[end]
    return total
