def divide_array(nums: list[int]) -> bool:
    ordered = sorted(nums)  # a sorted copy: equal values end up side by side
    for i in range(0, len(ordered), 2):
        first = ordered[i]
        second = ordered[i + 1]
        if first != second:
            return False  # no copy of first is left to be its partner
    return True
