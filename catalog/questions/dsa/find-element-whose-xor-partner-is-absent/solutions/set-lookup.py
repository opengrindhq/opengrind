def find_unpaired(nums: list[int], k: int) -> int:
    present = set(nums)
    for x in nums:
        if (x ^ k) not in present:
            return x
    return -1
