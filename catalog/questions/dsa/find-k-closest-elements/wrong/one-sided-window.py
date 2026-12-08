import bisect


def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    # Wrong on purpose: takes k values from x's insertion place and never looks left of it.
    start = min(bisect.bisect_left(arr, x), len(arr) - k)
    return arr[start:start + k]
