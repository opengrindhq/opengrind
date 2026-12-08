def subarray_and_xor(nums: list[int], k: int) -> int:
    result = 0
    for bit in range(30):
        run = 0
        total = 0
        for x in nums:
            if (x >> bit) & 1:
                run += 1
                total += min(run, k)
            else:
                run = 0
        if total & 1:
            result |= 1 << bit
    return result
