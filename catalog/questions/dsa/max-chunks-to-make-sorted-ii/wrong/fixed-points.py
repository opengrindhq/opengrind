def max_chunks_to_sorted(arr: list[int]) -> int:
    ordered = sorted(arr)
    return sum(1 for value, target in zip(arr, ordered) if value == target)
