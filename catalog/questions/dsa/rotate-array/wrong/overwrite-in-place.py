def rotate(nums: list[int], k: int) -> None:
    # Wrong on purpose: each value is written to its new place before the value there has been moved on.
    n = len(nums)
    k %= n
    for i in range(n):
        value = nums[i]
        place = (i + k) % n
        nums[place] = value
