def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    pairs = []
    for value in arr:
        gap = abs(value - x)
        pairs.append((gap, value))
    # Nearest first. On a tie the smaller value comes first.
    by_distance = sorted(pairs)
    nearest = [value for gap, value in by_distance[:k]]
    return sorted(nearest)
