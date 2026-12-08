def largest_integer(nums: list[int], k: int) -> int:
    # A window counts each number once, however many times it repeats inside the window.
    tally = {}
    for start in range(len(nums) - k + 1):
        for x in set(nums[start:start + k]):
            tally[x] = tally.get(x, 0) + 1
    return max((x for x, count in tally.items() if count == 1), default=-1)
