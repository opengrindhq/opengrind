def smallest_unreachable(arr: list[int]) -> int:
    reach = 0
    for a in arr:
        if a > reach + 1:
            # Every later element is at least as big, so none can fill this gap.
            break
        reach += a
    return reach + 1
