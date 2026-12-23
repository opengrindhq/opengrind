def total_hamming_distance(nums: list[int]) -> int:
    total = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            diff = nums[i] ^ nums[j]  # a 1 in every place where the two numbers differ
            distance = bin(diff).count("1")
            total += distance
    return total
