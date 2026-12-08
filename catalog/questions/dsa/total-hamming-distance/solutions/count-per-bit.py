def total_hamming_distance(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for bit in range(30):
        ones = sum((x >> bit) & 1 for x in nums)
        # A pair differs in this column when one number has a 1 there and the other has a 0.
        total += ones * (n - ones)
    return total
