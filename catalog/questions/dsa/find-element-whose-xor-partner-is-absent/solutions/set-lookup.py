def find_unpaired(nums: list[int], k: int) -> int:
    present = set(nums)
    for i in range(len(nums)):
        partner = nums[i] ^ k
        if partner not in present:
            return nums[i]
    return -1
