def largest_element(arr: list[int]) -> int:
    ordered = sorted(arr)  # a copy, so the caller's array keeps its order
    largest = ordered[-1]
    return largest
