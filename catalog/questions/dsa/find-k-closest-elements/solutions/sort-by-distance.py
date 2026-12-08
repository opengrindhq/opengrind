def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    nearest = sorted(arr, key=lambda v: (abs(v - x), v))[:k]
    return sorted(nearest)
