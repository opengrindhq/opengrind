def closest_to_target(arr: list[int], target: int) -> int:
    best = abs(arr[0] - target)
    for end in range(len(arr)):
        value = arr[end]
        for start in range(end, -1, -1):
            value &= arr[start]  # the AND of the range from start to end
            gap = abs(value - target)
            best = min(best, gap)
    return best
