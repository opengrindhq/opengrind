def repeated_n_times(nums: list[int]) -> int:
    seen = set()  # every value passed so far
    for i, x in enumerate(nums):
        if x in seen:
            return x
        seen.add(x)
    return -1
