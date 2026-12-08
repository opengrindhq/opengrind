def count_alternating_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: the total is kept in a signed 32-bit int, as a Java or C++ int would hold it.
    total = 0
    run = 0
    for i, value in enumerate(nums):
        if i > 0 and value != nums[i - 1]:
            run += 1
        else:
            run = 1
        total = (total + run) & 0xFFFFFFFF
    if total >= 2**31:
        total -= 2**32
    return total
