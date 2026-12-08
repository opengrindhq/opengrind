def sort_by_distance(arr: list[int], m: int) -> list[int]:
    # Wrong on purpose: equal distances are ordered by value, not by their place in the list.
    return sorted(arr, key=lambda x: (abs(x - m), x))
