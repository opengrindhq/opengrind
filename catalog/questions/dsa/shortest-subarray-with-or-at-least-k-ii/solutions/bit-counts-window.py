def minimum_subarray_length(nums, k):
    bit_count = [0] * 31

    def window_or():
        value = 0
        for b in range(31):
            if bit_count[b] > 0:
                value |= 1 << b
        return value

    best = -1
    left = 0
    for right, x in enumerate(nums):
        for b in range(31):
            if x >> b & 1:
                bit_count[b] += 1
        while left <= right and window_or() >= k:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
            y = nums[left]
            for b in range(31):
                if y >> b & 1:
                    bit_count[b] -= 1
            left += 1
    return best
