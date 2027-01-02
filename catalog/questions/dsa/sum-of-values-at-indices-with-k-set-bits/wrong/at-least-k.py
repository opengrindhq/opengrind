def sum_indices_with_k_set_bits(nums: list[int], k: int) -> int:
    # Wrong on purpose: takes every index with at least k ones, not exactly k.
    total = 0
    for i, value in enumerate(nums):
        ones = bin(i).count("1")
        if ones >= k:
            total += value
    return total
