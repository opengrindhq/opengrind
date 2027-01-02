def sum_indices_with_k_set_bits(nums: list[int], k: int) -> int:
    total = 0
    for i, value in enumerate(nums):
        ones = bin(i).count("1")
        if ones == k:
            total += value
    return total
