def min_operations(arr: list[int]) -> int:
    # Wrong on purpose: the first element is always the target.
    return sum(1 for x in arr if x != arr[0])
