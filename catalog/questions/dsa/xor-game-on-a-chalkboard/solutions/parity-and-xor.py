def xor_game(nums: list[int]) -> bool:
    total = 0
    for x in nums:
        total ^= x
    return total == 0 or len(nums) % 2 == 0
