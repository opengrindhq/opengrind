def min_halving_operations(nums: list[int]) -> int:
    # Wrong on purpose: the first value is never changed, and each later value is halved only as far as needed.
    ops = 0
    prev_parity = nums[0] % 2
    for x in nums[1:]:
        while x % 2 == prev_parity:
            x //= 2
            ops += 1
        prev_parity = x % 2
    return ops
