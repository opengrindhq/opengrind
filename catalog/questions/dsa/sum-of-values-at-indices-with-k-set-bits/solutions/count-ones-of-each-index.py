def sum_indices_with_k_set_bits(nums: list[int], k: int) -> int:
    total = 0
    for i, value in enumerate(nums):
        if bin(i).count("1") == k:
            total += value
    return total
