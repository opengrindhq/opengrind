def xor_length_sum(nums: list[int]) -> int:
    bits = 10
    # Running value 0 at index 0 is already counted for every bit.
    count = [[1, 0] for _ in range(bits)]
    index_sum = [[0, 0] for _ in range(bits)]
    total = 0
    prefix = 0
    for j in range(1, len(nums) + 1):
        prefix ^= nums[j - 1]
        for b in range(bits):
            v = (prefix >> b) & 1
            o = 1 - v
            total += (1 << b) * (j * count[b][o] - index_sum[b][o])
            count[b][v] += 1
            index_sum[b][v] += j
    return total
