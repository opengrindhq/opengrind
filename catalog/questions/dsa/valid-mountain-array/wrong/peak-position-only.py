def valid_mountain_array(arr: list[int]) -> bool:
    # Wrong on purpose: only checks where the highest value sits, never the slopes.
    if len(arr) < 3:
        return False
    peak = arr.index(max(arr))
    return 0 < peak < len(arr) - 1
