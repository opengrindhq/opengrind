def find_unpaired(nums: list[int], k: int) -> int:
    for x in nums:
        if not any(y == (x ^ k) for y in nums):
            return x
    return -1
