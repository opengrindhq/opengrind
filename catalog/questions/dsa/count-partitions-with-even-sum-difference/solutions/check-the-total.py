def count_partitions(nums: list[int]) -> int:
    # The difference is the total minus twice the right sum, so its parity is the total's parity.
    return len(nums) - 1 if sum(nums) % 2 == 0 else 0
