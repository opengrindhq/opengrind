def subarray_and_xor(nums: list[int], k: int) -> int:
    result = 0
    for bit in range(30):
        run = 0  # how many 1s in a row, in this place, end at the current number
        total = 0
        for end, x in enumerate(nums):
            if (x >> bit) & 1:
                run += 1
                counted = min(run, k)  # subarrays ending here whose AND has a 1 in this place
                total += counted
            else:
                run = 0
        if total % 2 == 1:
            result |= 1 << bit
    return result
