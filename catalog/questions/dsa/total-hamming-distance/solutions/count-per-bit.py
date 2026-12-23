def total_hamming_distance(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for bit in range(30):
        ones = sum((x >> bit) & 1 for x in nums)
        zeros = n - ones
        # A pair differs in this column when one number has a 1 there and the other has a 0.
        differ = ones * zeros
        total += differ
    return total
