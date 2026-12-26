def smallest_unreachable(arr: list[int]) -> int:
    # Every value from 1 to reach can be made.
    reach = 0
    for a in arr:
        if a > reach + 1:
            # Every later element is at least as big, so none can help make reach + 1.
            break
        reach += a
    return reach + 1
