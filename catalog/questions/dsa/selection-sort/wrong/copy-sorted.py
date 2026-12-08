def selection_sort(arr: list[int]) -> list[int]:
    # Wrong on purpose: sorts a copy and leaves the caller's list unchanged.
    return sorted(arr)
