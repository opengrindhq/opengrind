def sort_by_distance(arr: list[int], m: int) -> list[int]:
    return sorted(arr, key=lambda x: abs(x - m))
