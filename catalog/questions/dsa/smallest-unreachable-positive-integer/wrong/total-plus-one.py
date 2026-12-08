def smallest_unreachable(arr: list[int]) -> int:
    # Wrong on purpose: assumes every value up to the total can be made.
    return sum(arr) + 1
