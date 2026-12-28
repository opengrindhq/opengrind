def xor_length_sum(nums: list[int]) -> int:
    bits = 10  # values go up to 1000, which needs ten bits
    # Cut 0 comes before every value and holds 0, so each bit has seen one 0, at cut 0.
    count = [[1, 0] for _ in range(bits)]
    index_sum = [[0, 0] for _ in range(bits)]
    prefix = 0
    total = 0
    for j in range(1, len(nums) + 1):
        prefix ^= nums[j - 1]
        for b in range(bits):
            v = (prefix >> b) & 1
            o = 1 - v
            starts = count[b][o]
            if starts > 0:
                start_sum = index_sum[b][o]
                lengths = starts * j - start_sum
                worth = 1 << b
                added = lengths * worth
                total += added
            count[b][v] += 1
            index_sum[b][v] += j
    return total
