def min_operations(arr: list[int]) -> int:
    # Wrong on purpose: the first element may have few copies, so another target can cost less.
    return sum(1 for x in arr if x != arr[0])
