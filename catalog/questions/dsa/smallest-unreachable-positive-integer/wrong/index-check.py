def smallest_unreachable(arr: list[int]) -> int:
    # Wrong on purpose: assumes each element adds exactly one to what can be made.
    for i, a in enumerate(arr):
        if a > i + 1:
            return i + 1
    return len(arr) + 1
