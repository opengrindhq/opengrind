def subarray_and_xor(nums: list[int], k: int) -> int:
    # Wrong on purpose: ignores k, so every run counts in full.
    result = 0
    for bit in range(30):
        run = 0
        total = 0
        for x in nums:
            if (x >> bit) & 1:
                run += 1
                total += run
            else:
                run = 0
        if total & 1:
            result |= 1 << bit
    return result
